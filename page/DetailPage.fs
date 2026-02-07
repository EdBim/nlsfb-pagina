module DetailPage

open Feliz.ViewEngine

let render (item: Database.NlsfbItem) (breadcrumbs: Database.NlsfbItem list) =
    let children = Database.getChildren item.ID
    
    Html.html [
        Html.head [
            Html.title item.ClassTextNotation
            Html.meta [ prop.charset "utf-8" ]
            Html.meta [ prop.name "viewport"; prop.content "width=device-width, initial-scale=1" ]
            Html.style """
                body { font-family: Arial, sans-serif; margin: 20px; max-width: 900px; }
                .breadcrumbs { margin: 20px 0; font-size: 14px; }
                .breadcrumbs a { margin: 0 5px; color: #2196F3; text-decoration: none; }
                .breadcrumbs a:hover { text-decoration: underline; }
                .breadcrumbs span { color: #666; }
                .header { display: flex; gap: 20px; margin: 20px 0; }
                .icon { width: 100px; height: 100px; background: #e0e0e0; border-radius: 8px; display: flex; align-items: center; justify-content: center; }
                .title-section h1 { margin: 0; font-size: 24px; }
                .title-section p { color: #666; margin: 5px 0 0 0; }
                .section { margin: 30px 0; }
                .section h2 { font-size: 16px; font-weight: bold; margin: 15px 0 10px 0; border-bottom: 1px solid #ccc; padding-bottom: 5px; }
                .section p { margin: 10px 0; line-height: 1.6; }
                .inbegrepen-list { list-style: none; padding: 0; margin: 10px 0; }
                .inbegrepen-list li { margin: 8px 0; }
                .inbegrepen-list a { color: #2196F3; text-decoration: none; }
                .inbegrepen-list a:hover { text-decoration: underline; }
                .back-link { margin: 20px 0; }
                .back-link a { color: #2196F3; text-decoration: none; }
            """
        ]
        Html.body [
            Html.div [
                prop.className "breadcrumbs"
                prop.children [
                    Html.a [ prop.href "/"; prop.text "Root" ]
                    for bc in breadcrumbs do
                        Html.span " > "
                        Html.a [ prop.href $"/{bc.ID}"; prop.text bc.ClassTextNotation ]
                    Html.span " > "
                    Html.span item.ClassTextNotation
                ]
            ]
            
            Html.div [
                prop.className "header"
                prop.children [
                    Html.div [
                        prop.className "icon"
                        prop.text "[Icon]"
                    ]
                    Html.div [
                        prop.className "title-section"
                        prop.children [
                            Html.h1 [
                                Html.a [ prop.href $"/{item.ID}"; prop.text item.ClassTextNotation; prop.style [ style.color "inherit" ] ]
                            ]
                            (let path = Database.getPathToRoot item.ID
                             let allDescriptions = (path |> List.filter (fun p -> p.ID <> item.ID) |> List.map (fun p -> p.Description)) @ [item.Description]
                             let tailDescriptions = List.tail allDescriptions
                             let combinedDescription = String.concat " ; " tailDescriptions
                             Html.p combinedDescription)
                            Html.p [ prop.style [ style.color "#999"; style.fontSize 12 ]; prop.text $"Code: {item.ClassCodeNotation}" ]
                        ]
                    ]
                ]
            ]
            
            Html.div [
                prop.className "section"
                prop.children [
                    Html.h2 "Omschrijving"
                    Html.p item.Description
                ]
            ]
            
            Html.div [
                prop.className "section"
                prop.children [
                    Html.h2 "Description"
                    Html.p (if item.DescriptionEn.Length > 0 then item.DescriptionEn else "Geen informatie beschikbaar")
                ]
            ]
            
            Html.div [
                prop.className "section"
                prop.children [
                    Html.h2 "Inbegrepen"
                    if children.Length > 0 then
                        Html.ul [
                            prop.className "inbegrepen-list"
                            prop.children [
                                for child in children do
                                    Html.li [
                                        Html.a [ 
                                            prop.href $"/{child.ID}"
                                            prop.text child.ClassTextNotation
                                        ]
                                    ]
                            ]
                        ]
                    else
                        Html.p "(geen)"
                ]
            ]
            
            Html.div [
                prop.className "section"
                prop.children [
                    Html.h2 "Uitgezonderd"
                    Html.p "(geen)"
                ]
            ]
            
            Html.div [
                prop.className "section"
                prop.children [
                    Html.h2 "Meeteenheid"
                    Html.p "m² (vierkante meter)"
                ]
            ]
        ]
    ]
    |> Render.htmlView

let renderMultiple (items: Database.NlsfbItem list) (title: string) (breadcrumbs: Database.NlsfbItem list) =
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
                .details-container { display: flex; gap: 20px; flex-wrap: wrap; padding: 20px 0; }
                .detail-item { flex: 0 0 500px; border: 1px solid #ddd; border-radius: 4px; padding: 20px; background: #fafafa; }
                .header { display: flex; gap: 20px; margin: 0 0 20px 0; }
                .icon { width: 80px; height: 80px; background: #e0e0e0; border-radius: 8px; display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
                .title-section h2 { margin: 0; font-size: 18px; }
                .title-section p { color: #666; margin: 5px 0 0 0; font-size: 13px; }
                .section { margin: 15px 0; }
                .section h3 { font-size: 12px; font-weight: bold; margin: 10px 0 5px 0; border-bottom: 1px solid #ccc; padding-bottom: 3px; }
                .section p { margin: 5px 0; line-height: 1.5; font-size: 13px; }
                .inbegrepen-list { list-style: none; padding: 0; margin: 5px 0; }
                .inbegrepen-list li { margin: 3px 0; font-size: 13px; }
                .inbegrepen-list a { color: #2196F3; text-decoration: none; }
                .inbegrepen-list a:hover { text-decoration: underline; }
            """
        ]
        Html.body [
            Html.div [
                prop.className "breadcrumbs"
                prop.children [
                    Html.a [ prop.href "/"; prop.text "Root" ]
                    for bc in breadcrumbs do
                        Html.span " > "
                        Html.a [ prop.href $"/{bc.ID}"; prop.text bc.ClassTextNotation ]
                ]
            ]
            
            Html.div [
                prop.className "details-container"
                prop.children [
                    for item in items do
                        let children = Database.getChildren item.ID
                        Html.div [
                            prop.className "detail-item"
                            prop.children [
                                Html.div [
                                    prop.className "header"
                                    prop.children [
                                        Html.div [
                                            prop.className "icon"
                                            prop.text "[Icon]"
                                        ]
                                        Html.div [
                                            prop.className "title-section"
                                            prop.children [
                                                Html.h2 [
                                                    Html.a [ prop.href $"/{item.ID}"; prop.text item.ClassTextNotation; prop.style [ style.color "inherit" ] ]
                                                ]
                                                (let path = Database.getPathToRoot item.ID
                                                 let allDescriptions = (path |> List.filter (fun p -> p.ID <> item.ID) |> List.map (fun p -> p.Description)) @ [item.Description]
                                                 let tailDescriptions = List.tail allDescriptions
                                                 let combinedDescription = String.concat " ; " tailDescriptions
                                                 Html.p combinedDescription)
                                                Html.p [ prop.style [ style.color "#999"; style.fontSize 11 ]; prop.text $"Code: {item.ClassCodeNotation}" ]
                                            ]
                                        ]
                                    ]
                                ]
                                
                                Html.div [
                                    prop.className "section"
                                    prop.children [
                                        Html.h3 "Omschrijving"
                                        Html.p item.Description
                                    ]
                                ]
                                
                                Html.div [
                                    prop.className "section"
                                    prop.children [
                                        Html.h3 "Description"
                                        Html.p (if item.DescriptionEn.Length > 0 then item.DescriptionEn else "Geen informatie beschikbaar")
                                    ]
                                ]
                                
                                Html.div [
                                    prop.className "section"
                                    prop.children [
                                        Html.h3 "Inbegrepen"
                                        if children.Length > 0 then
                                            Html.ul [
                                                prop.className "inbegrepen-list"
                                                prop.children [
                                                    for child in children do
                                                        Html.li [
                                                            Html.a [ 
                                                                prop.href $"/{child.ID}"
                                                                prop.text child.ClassTextNotation
                                                            ]
                                                        ]
                                                ]
                                            ]
                                        else
                                            Html.p "(geen)"
                                    ]
                                ]
                                
                                Html.div [
                                    prop.className "section"
                                    prop.children [
                                        Html.h3 "Uitgezonderd"
                                        Html.p "(geen)"
                                    ]
                                ]
                                
                                Html.div [
                                    prop.className "section"
                                    prop.children [
                                        Html.h3 "Meeteenheid"
                                        Html.p "m² (vierkante meter)"
                                    ]
                                ]
                            ]
                        ]
                ]
            ]
        ]
    ]
    |> Render.htmlView