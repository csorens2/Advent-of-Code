module Day3

open System.IO

let ParseInput filepath = 
    
    let gridArray = 
        File.ReadLines(filepath)
        |> Seq.map (fun line -> Seq.toArray line)
        |> Seq.toArray

    seq {
        for y in [0..Array.length gridArray - 1] do
            for x in [0..Array.length gridArray[0] - 1] do 
                if gridArray[y][x] = '#' then 
                    yield (y,x)
    }
    |> Set.ofSeq


let Part1 input = 

    let getSquaresForPoint (toProcessY, toProcessX) = 
        let oppositeCorners = 
            input
            |> Set.filter (fun (toCheckY, toCheckX) ->
                (toProcessY,toProcessX) <> (toCheckY, toCheckX) &&
                abs (toCheckY - toProcessY) = abs (toCheckX - toProcessX))

        oppositeCorners
        |> Seq.map (fun (oppositeY, oppositeX) -> 
            Set [
                (toProcessY, toProcessX);
                (toProcessY, oppositeX);
                (oppositeY, toProcessX);
                (oppositeY, oppositeX)
            ])
        |> Seq.filter (fun squareSet -> Set.count (Set.intersect squareSet input) = 4)

    input
    |> Seq.collect getSquaresForPoint
    |> Set.ofSeq
    |> Set.count

let Part2 input = 

    let processPoint (toProcessY, toProcessX) = 
        
        let processPointPair (otherY, otherX) = 
            let deltaY = otherY - toProcessY
            let deltaX = otherX - toProcessX
            
            let point3 = (otherY + deltaX, otherX - deltaY)

            let point4 = (toProcessY + deltaX, toProcessX - deltaY)
                
            Set [(toProcessY, toProcessX); (otherY, otherX); point3; point4]
           
        Set.remove (toProcessY, toProcessX) input
        |> Seq.map processPointPair
        |> Seq.filter (fun pointSet -> Set.count (Set.intersect pointSet input) = 4)

    input
    |> Seq.collect processPoint
    |> Set.ofSeq
    |> Set.count