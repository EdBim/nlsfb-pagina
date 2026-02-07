module Database

open Microsoft.Data.Sqlite
open System

type NlsfbItem = {
    ID: int
    ParentID: int
    ClassCodeNotation: string
    ClassTextNotation: string
    Description: string
    Remarks: string
    DescriptionEn: string
    Icon: string
}

let dbPath = @".\NLSFB2005.sqlite"

let private readItem (reader: SqliteDataReader) : NlsfbItem =
    {
        ID = reader.GetInt32(0)
        ParentID = reader.GetInt32(1)
        ClassCodeNotation = if reader.IsDBNull(2) then "" else reader.GetString(2)
        ClassTextNotation = if reader.IsDBNull(3) then "" else reader.GetString(3)
        Description = if reader.IsDBNull(4) then "" else reader.GetString(4)
        Remarks = if reader.IsDBNull(5) then "" else reader.GetString(5)
        DescriptionEn = if reader.IsDBNull(6) then "" else reader.GetString(6)
        Icon = if reader.IsDBNull(7) then "" else reader.GetString(7)
    }

let getRootElements () : NlsfbItem list =
    use connection = new SqliteConnection($"Data Source={dbPath}")
    connection.Open()
    
    use command = connection.CreateCommand()
    command.CommandText <- """
        SELECT ID, ParentID, ClassCodeNotation, ClassTextNotation, 
               Description, Remarks, DescriptionEn, Icon
        FROM NLSFB2005
        WHERE ParentID = -1
        ORDER BY ID
    """
    
    use reader = command.ExecuteReader()
    
    let mutable items = []
    while reader.Read() do
        items <- readItem reader :: items
    
    List.rev items

let getChildren (parentId: int) : NlsfbItem list =
    use connection = new SqliteConnection($"Data Source={dbPath}")
    connection.Open()
    
    use command = connection.CreateCommand()
    command.CommandText <- """
        SELECT ID, ParentID, ClassCodeNotation, ClassTextNotation, 
               Description, Remarks, DescriptionEn, Icon
        FROM NLSFB2005
        WHERE ParentID = @parentId
        ORDER BY ID
    """
    command.Parameters.AddWithValue("@parentId", parentId) |> ignore
    
    use reader = command.ExecuteReader()
    
    let mutable items = []
    while reader.Read() do
        items <- readItem reader :: items
    
    List.rev items

let getItemById (id: int) : NlsfbItem option =
    use connection = new SqliteConnection($"Data Source={dbPath}")
    connection.Open()
    
    use command = connection.CreateCommand()
    command.CommandText <- """
        SELECT ID, ParentID, ClassCodeNotation, ClassTextNotation, 
               Description, Remarks, DescriptionEn, Icon
        FROM NLSFB2005
        WHERE ID = @id
    """
    command.Parameters.AddWithValue("@id", id) |> ignore
    
    use reader = command.ExecuteReader()
    
    if reader.Read() then
        Some (readItem reader)
    else
        None

let getPathToRoot (id: int) : NlsfbItem list =
    let rec buildPath currentId acc =
        match getItemById currentId with
        | None -> acc
        | Some item ->
            if item.ParentID = -1 then
                item :: acc
            else
                buildPath item.ParentID (item :: acc)
    
    buildPath id []
