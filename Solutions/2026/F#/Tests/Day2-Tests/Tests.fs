module Tests

open Xunit
open Day2

[<Fact>]
let ``Part1 Example1`` () = 
    let input = ParseInput("Example1.txt")
    Assert.Equal(11, Part1 input)
[<Fact>]
let ``Part1 Example2`` () = 
    let input = ParseInput("Example2.txt")
    Assert.Equal(30, Part1 input)
[<Fact>]
let ``Part1 Example3`` () = 
    let input = ParseInput("Example3.txt")
    Assert.Equal(35, Part1 input)

[<Fact>]
let ``Part1 Input`` () = 
    let input = ParseInput("Input.txt")
    Assert.Equal(3880, Part1 input)

[<Fact>]
let ``Part2 Example4`` () = 
    let input = ParseInput("Example4.txt")
    Assert.Equal(33, Part2 input)
[<Fact>]
let ``Part2 Example5`` () = 
    let input = ParseInput("Example5.txt")
    Assert.Equal(55, Part2 input)
[<Fact>]
let ``Part2 Example6`` () = 
    let input = ParseInput("Example6.txt")
    Assert.Equal(103, Part2 input)

[<Fact>]
let ``Part2 Input`` () = 
    let input = ParseInput("Input.txt")
    Assert.Equal(6391, Part2 input)