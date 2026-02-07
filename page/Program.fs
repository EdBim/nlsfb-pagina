open System
open Giraffe
open Microsoft.AspNetCore.Builder

let rootHandler : HttpHandler =
    fun next ctx ->
        let html = RootTable.render "NL-SfB Root Elements"
        htmlString html next ctx

let childrenHandler (id: int) : HttpHandler =
    fun next ctx ->
        let items = Database.getChildren id
        let path = Database.getPathToRoot id
        let html = ChildTable.render items $"Children of ID {id}" path
        htmlString html next ctx

let detailHandler (id: int) : HttpHandler =
    fun next ctx ->
        match Database.getItemById id with
        | Some item ->
            let path = Database.getPathToRoot id
            let children = Database.getChildren id
            // Show detail page for each child
            let html = DetailPage.renderMultiple children $"Details of Children in {item.ClassTextNotation}" path
            htmlString html next ctx
        | None ->
            text "Item not found" next ctx

let webApp =
    choose [
        GET >=> route "/" >=> rootHandler
        GET >=> routef "/%i" detailHandler
        setStatusCode 404 >=> text "Not Found"
    ]

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)
    builder.Services.AddGiraffe() |> ignore
    
    let app = builder.Build()
    app.UseGiraffe webApp
    
    app.Run()
    0
