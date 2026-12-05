module Day1

open System.IO

let ParseInput filepath = 
    File.ReadLines(filepath)
    |> Seq.map int

let NumsFolder mapAcc next = 
    match Map.tryFind next mapAcc with 
    | Some(prevCount) -> Map.add next (prevCount + 1) mapAcc
    | None -> Map.add next 1 mapAcc


let Part1 (input: int seq) = 
    
    input
    |> Seq.fold NumsFolder Map.empty
    |> Map.toSeq
    |> Seq.sortByDescending (fun (_, count) -> count)
    |> Seq.take 3
    |> Seq.fold (fun acc (num, _) -> acc * num) 1

let Part2 input = 
    
    input
    |> Seq.fold NumsFolder Map.empty
    |> Map.toSeq
    |> Seq.sortBy (fun (_, count) -> count)
    |> Seq.take 3
    |> Seq.fold (fun acc (num, _) -> acc * num) 1