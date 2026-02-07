module RootTable

open Feliz.ViewEngine

let render (title: string) =
    // Get root chapters (ParentID = -1)
    let chapters = Database.getRootElements()
    
    // For each chapter, get its children
    let chaptersWithChildren = 
        chapters 
        |> List.map (fun chapter -> (chapter, Database.getChildren chapter.ID))
        |> List.sortBy (fun (chapter, _) -> chapter.ID)
    
    Html.html [
        Html.head [
            Html.title title
            Html.meta [ prop.charset "utf-8" ]
            Html.meta [ prop.name "viewport"; prop.content "width=device-width, initial-scale=1" ]
            Html.style """
                body { font-family: Arial, sans-serif; margin: 20px; }
                .category-container { display: flex; flex-wrap: wrap; gap: 0; margin: 20px 0; }
                .category-column { flex: 1; min-width: 250px; border: 1px solid #000; }
                .category-header { background-color: #fff; border-bottom: 2px solid #000; padding: 10px; font-weight: bold; text-align: center; }
                .category-item { border-bottom: 1px solid #000; padding: 8px; background-color: #fff; }
                .category-item:last-child { border-bottom: none; }
                .category-item a { color: #2196F3; text-decoration: none; display: block; }
                .category-item a:hover { background-color: #f5f5f5; }
                .item-notation { color: #000; font-weight: bold; }
                .item-desc { color: #333; font-size: 0.9em; }
            """
        ]
        Html.body [
            Html.h1 title
            Html.div [
                prop.className "category-container"
                prop.children [
                    for (chapter, children) in chaptersWithChildren do
                        Html.div [
                            prop.className "category-column"
                            prop.children [
                                Html.div [
                                    prop.className "category-header"
                                    prop.text $"{chapter.ClassTextNotation}\n{chapter.Description}"
                                ]
                                for child in children do
                                    Html.div [
                                        prop.className "category-item"
                                        prop.children [
                                            Html.a [
                                                prop.href $"/{child.ID}"
                                                prop.children [
                                                    Html.span [ prop.className "item-notation"; prop.text child.ClassTextNotation ]
                                                    Html.br []
                                                    Html.span [ prop.className "item-desc"; prop.text child.Description ]
                                                ]
                                            ]
                                        ]
                                    ]
                            ]
                        ]
                ]
            ]
        ]
    ]
    |> Render.htmlView
