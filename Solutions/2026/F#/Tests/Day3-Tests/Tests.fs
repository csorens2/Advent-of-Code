module Tests

open Xunit
open Day3

[<Fact>]
let ``Part1 Example 1`` () = 
    let input = ParseInput("Example1.txt")
    Assert.Equal(1, Part1 input)

[<Fact>]
let ``Part1 Example 2`` () = 
    let input = ParseInput("Example2.txt")
    Assert.Equal(2, Part1 input)

[<Fact>]
let ``Part1 Example 3`` () = 
    let input = ParseInput("Example3.txt")
    Assert.Equal(5, Part1 input)

[<Fact>]
let ``Part1 Example 4`` () = 
    let input = ParseInput("Example4.txt")
    Assert.Equal(30, Part1 input)

[<Fact>]
let ``Part1 Input`` () = 
    let input = ParseInput("Input.txt")
    Assert.Equal(300, Part1 input)

[<Fact>]
let ``Part2 Example 5`` () = 
    let input = ParseInput("Example5.txt")
    Assert.Equal(1, Part2 input)

[<Fact>]
let ``Part2 Example 6`` () = 
    let input = ParseInput("Example6.txt")
    Assert.Equal(6, Part2 input)

[<Fact>]
let ``Part2 Example 7`` () = 
    let input = ParseInput("Example7.txt")
    Assert.Equal(5, Part2 input)

[<Fact>]
let ``Part2 Input`` () = 
    let input = ParseInput("Input.txt")
    Assert.Equal(1219, Part2 input)