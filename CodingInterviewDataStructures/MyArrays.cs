namespace CodingInterviewDataStructures;

public class MyArrays
{
    public int[] RemoveEven(int[] arr)
    {
     //   return arr.Where(x => x % 2 != 0).ToArray();

     var result = new List<int>();

     foreach (var x in arr)
     {
         if (x % 2 == 0) continue;
         result.Add(x);
         
     }
     return result.ToArray();

    }

    public int[] MergeArrays(int[] arr1, int[] arr2)
    {
       var result = new List<int>();
       var counter = 0;
       var counter2 = 0;
       var counter3 = 0;
       
       while (counter < arr1.Length || counter < arr2.Length)
       {
           if (arr1[counter2] == arr2[counter3])
           {
             result.Add(arr1[counter]);
               counter++;
               counter2++;
               
               
           }else if (arr1[counter2] > arr2[counter3])
           {
               result.Add(arr1[counter3]);
               counter3++;
               counter++;
           }else if (arr1[counter2] < arr2[counter3])
           {   
               result.Add(arr1[counter2]);
               counter2++;
               counter3++;
               
           }
       }


       if (counter2 < arr1.Length)
       {
           foreach (var x in arr1)
           {
               result.Add(x);
           }
       }


       if (counter3 < arr2.Length)
       {
           foreach (var x in arr2)
           {
               result.Add(x);
           }
       }
       
       return result.ToArray();
    }
}