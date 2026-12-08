module Day2

open System.IO
open System

type Color = 
    | Red = 0
    | Orange = 1
    | Yellow = 2
    | Green = 3
    | Blue = 4
    | Violet = 5


let ParseInput filepath = 

    let parseChar toParse = 
        match toParse with 
        | 'r' -> Color.Red
        | 'o' -> Color.Orange
        | 'y' -> Color.Yellow
        | 'g' -> Color.Green
        | 'b' -> Color.Blue
        | 'v' -> Color.Violet
        | _ -> failwith "Unknown char"

    File.ReadLines(filepath)
    |> Seq.head
    |> Seq.map parseChar

let rec ProcessProgram remainingWaypoints currWaypoint = 
    if List.isEmpty remainingWaypoints then 
        0
    else
        let nextRemainingWaypoints = List.tail remainingWaypoints
        let nextWaypoint = List.head remainingWaypoints
        let nextWaypointVal = int nextWaypoint
        let currWaypointVal = int currWaypoint

        if currWaypointVal = nextWaypointVal then 
            6 + (ProcessProgram nextRemainingWaypoints nextWaypoint)
        else if currWaypointVal < nextWaypointVal then 
            (nextWaypointVal - currWaypointVal) + (ProcessProgram nextRemainingWaypoints nextWaypoint)
        else
            (6 - currWaypointVal + nextWaypointVal) + (ProcessProgram nextRemainingWaypoints nextWaypoint)

let Part1 input = 
    ProcessProgram (Seq.toList input) Color.Red

let Part2 input = 

    let colorMap =
        let baseMap = 
            Enum.GetValues<Color>()
            |> Seq.map (fun color -> (color, 0))
            |> Map.ofSeq

        let foldMap (accMap: Map<Color, int>) nextColor = 
            Map.add nextColor (accMap[nextColor] + 1) accMap

        input
        |> Seq.fold foldMap baseMap

    let rearrangedProgram = 
        Enum.GetValues<Color>()
        |> Seq.tail
        |> Seq.rev
        |> Seq.append (Seq.singleton Color.Red)
        |> Seq.fold (fun acc nextColor -> (List.init colorMap[nextColor] (fun _ -> nextColor) @ acc)) List.empty 
        |> Seq.rev
        |> Seq.toList

    ProcessProgram rearrangedProgram Color.Red
