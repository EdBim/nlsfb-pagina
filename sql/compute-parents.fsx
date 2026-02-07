#!/usr/bin/env dotnet fsi

#r "nuget: Microsoft.Data.Sqlite"

open System
open Microsoft.Data.Sqlite

let dbPath = @"c:\Users\Edward\OneDrive - Ketenstandaard\Moederbestanden (OneDrive)\OTL\Database\Weergave\sql/NLSFB2005.sqlite"

let getParentNotation (notation: string) : string option =
    let trimmed = notation.Trim('(', ')')
    printfn "%A" trimmed
    
    match trimmed with
    | s when System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d-$") ->
        // (x-) has no parent
        None
    | s when System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d\d$") ->
        // (xy) -> parent is (x-)
        let x = s.[0]
        Some $"({x}-)"
    | s when System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d\d\.\d\d$") ->
        // (xy.zw) -> parent is (xy.z)
        let parent = s.Substring(0, s.Length - 1)
        Some $"({parent})"
    | s when System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d\d\.\d$") ->
        // (xy.z) -> parent is (xy)
        let parent = s.Substring(0, s.IndexOf('.'))
        Some $"({parent})"
    | _ ->
        None

let connectionString = $"Data Source={dbPath}"

try
    use connection = new SqliteConnection(connectionString)
    connection.Open()
    
    // Build a map of notations to IDs
    let notationToIdMap = 
        use mapCommand = connection.CreateCommand()
        mapCommand.CommandText <- "SELECT ID, ClassTextNotation FROM NLSFB2005"
        use mapReader = mapCommand.ExecuteReader()
        
        let mutable map = Map.empty
        while mapReader.Read() do
            let id = mapReader.GetInt32(0)
            let notation = mapReader.GetString(1)
            map <- map.Add(notation, id)
        map
    
    use command = connection.CreateCommand()
    command.CommandText <- "SELECT ID, ClassTextNotation FROM NLSFB2005 ORDER BY ID"
    
    use reader = command.ExecuteReader()
    
    printfn "%-20s | %-20s | %-10s" "TextNotation" "Parent" "ParentID"
    printfn "%s+%s+%s" (String.replicate 20 "-") (String.replicate 22 "-") (String.replicate 12 "-")
    
    let mutable updates = []
    
    while reader.Read() do
        let id = reader.GetInt32(0)
        let notation = reader.GetString(1)
        if not (notation.StartsWith("(0")) then
            let parent = getParentNotation notation
            match parent with
            | Some p ->
                let parentId = notationToIdMap |> Map.tryFind p
                let parentIdStr = match parentId with Some pid -> pid.ToString() | None -> "NOT FOUND"
                printfn "%-20s | %-20s | %-10s" notation p parentIdStr
                match parentId with
                | Some pid -> updates <- (id, pid) :: updates
                | None -> ()
            | None ->
                printfn "%-20s | %-20s | %-10s" notation "ROOT" "-1"
                updates <- (id, -1) :: updates
        else
            printfn "%-20s | %-20s | %-10s" notation "IGNORED" "0"
            updates <- (id, 0) :: updates
    
    // Update the database with computed parent IDs
    printfn "\nUpdating database..."
    for (id, parentId) in updates do
        use updateCommand = connection.CreateCommand()
        updateCommand.CommandText <- "UPDATE NLSFB2005 SET ParentID = @parentId WHERE ID = @id"
        updateCommand.Parameters.AddWithValue("@id", id) |> ignore
        updateCommand.Parameters.AddWithValue("@parentId", parentId) |> ignore
        updateCommand.ExecuteNonQuery() |> ignore
    
    printfn "Updated %d rows" updates.Length
    printfn "\nDone!"
    
with ex ->
    printfn "Error: %s" ex.Message
