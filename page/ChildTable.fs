module ChildTable

open Feliz.ViewEngine

let render (items: Database.NlsfbItem list) (title: string) (breadcrumbs: Database.NlsfbItem list) =
    Html.html [
        Html.head [
            Html.title title
            Html.meta [ prop.charset "utf-8" ]
            Html.meta [ prop.name "viewport"; prop.content "width=device-width, initial-scale=1" ]
            Html.style """
                body { font-family: Arial, sans-serif; margin: 20px; }
                .breadcrumbs { margin: 20px 0; font-size: 14px; }
                .breadcrumbs a { margin: 0 5px; color: #2196F3; text-decoration: none; }
                .breadcrumbs a:hover { text-decoration: underline; }
                .breadcrumbs span { color: #666; }
                table { border-collapse: collapse; width: 100%; margin: 20px 0; }
                th, td { border: 1px solid #000; padding: 12px; text-align: left; }
                th { background-color: #f0f0f0; font-weight: bold; border: 1px solid #000; }
                .inbegrepen-column { width: 30%; }
                .inbegrepen-item { display: block; margin: 5px 0; }
                .inbegrepen-item a { color: #2196F3; text-decoration: none; }
                .inbegrepen-item a:hover { text-decoration: underline; }
            """
        ]
        Html.body [
            Html.h1 title
            Html.div [
                prop.className "breadcrumbs"
                prop.children [
                    Html.a [ prop.href "/"; prop.text "Root" ]
                    for item in breadcrumbs do
                        Html.span " > "
                        Html.a [ prop.href $"/{item.ID}"; prop.text item.ClassTextNotation ]
                ]
            ]
            Html.table [
                Html.thead [
                    Html.tr [
                        Html.th "Code"
                        Html.th "Text Notation"
                        Html.th "Description"
                        Html.th [ prop.className "inbegrepen-column"; prop.text "Inbegrepen" ]
                    ]
                ]
                Html.tbody [
                    for item in items do
                        let children = Database.getChildren item.ID
                        Html.tr [
                            Html.td item.ClassCodeNotation
                            Html.td item.ClassTextNotation
                            Html.td item.Description
                            Html.td [
                                prop.className "inbegrepen-column"
                                prop.children [
                                    for child in children do
                                        Html.span [
                                            prop.className "inbegrepen-item"
                                            prop.children [
                                                Html.a [
                                                    prop.href $"/{child.ID}"
                                                    prop.text child.ClassTextNotation
                                                ]
                                            ]
                                        ]
                                    if children.IsEmpty then
                                        Html.span "(geen)"
                                ]
                            ]
                        ]
                ]
            ]
        ]
    ]
    |> Render.htmlView
