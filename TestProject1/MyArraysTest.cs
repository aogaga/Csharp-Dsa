using CodingInterviewDataStructures;
using System;
using Xunit.Abstractions;

namespace TestProject1;

public class MyArraysTest
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly MyArrays _arrays;

    public MyArraysTest(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _arrays = new MyArrays();
    }


    [Theory]
    [MemberData(nameof(RemoveEvenestData))]
    public void RemoveEvenTest(int[] arr, int[] expected)
    {
       // Arrange 

       var result = _arrays.RemoveEven(arr);
       
       
       Assert.Equal(expected, result);

    }

    [Theory]
    [MemberData(nameof(MergeArraystData))]
    public void MergeArrays(int[] arr1, int[] arr2, int[] expected)
    {
        var result = _arrays.MergeArrays(arr1, arr2);
        
        _testOutputHelper.WriteLine(result.ToString());
        Assert.Equal(expected, result);
    }


    public static IEnumerable<object[]> MergeArraystData()
    {
        return new List<object[]>
        {
            new object[] { new int[] { 1, 3, 4, 5 }, new int[] { 2, 6, 7, 8 }, new int[] { 1, 2, 3, 4, 5, 6, 7, 8 } }
        };
    }
    public static IEnumerable<object[]> RemoveEvenestData(){
      return   new List<object[]>
        {
            new object[] {new int[] { 1, 2, 4, 5, 10, 6, 3 }, new int [] {1, 5, 3 }},
            new object[] {new int[] { -23,1,-2,5,44,-9,8}, new int [] {-23,1,5,-9}},
            new object[] {new int[] {4,-3,56,29,-39,-94,87}, new int [] {-3,29,-39,87}}
        };

    }
   
}