namespace Homework3 {
    internal class Program {
        static void Main(string[] args) {
            int[] randomArray = RandomArrayGenerate(5);

            Console.WriteLine($"[{string.Join(", ", randomArray)}]");

            //int[] sortedArray = BubbleSort(randomArray);
            //Console.WriteLine($"[{string.Join(", ", sortedArray)}]");

            //int[] reversedArray = Reverse(randomArray);
            //Console.WriteLine($"[{string.Join(", ", reversedArray)}]");

            //int indexOfElement = IndexOf(randomArray, 5);
            //Console.WriteLine(indexOfElement);

            //int lastIndexOfElement = LastIndexOf(randomArray, 5);
            //Console.WriteLine(indexOfElement);

            //int[] resizedArray = ResizeArray(randomArray, 7);
            //Console.WriteLine($"[{string.Join(", ", resizedArray)}]");

            //int[] allOddElements = FindAllOddElementsInArray(randomArray);
            //Console.WriteLine($"[{string.Join(", ", allOddElements)}]");

            //int[] removedElementByIndexArray = RemoveAt(randomArray, 2);
            //Console.WriteLine($"[{string.Join(", ", removedElementByIndexArray)}]");

            //int[] removedElementByValueArray = Remove(randomArray, 2);
            //Console.WriteLine($"[{string.Join(", ", removedElementByValueArray)}]");

            //bool isContain = Contains(randomArray, 2);
            //Console.WriteLine(isContain);
        }

        static int[] RandomArrayGenerate(int arraySize) {
            Random rnd = new Random();
            int[] arr = new int[arraySize];

            for(int i = 0; i < arr.Length; i++) {
                arr[i] = rnd.Next(1, 101);
            }

            return arr;
        }

        static int[] BubbleSort(int[] array) {
            for(int i = 0; i < array.Length - 1; i++) {
                for(int j = i+1; j < array.Length; j++) {
                    if (array[i] > array[j]) {
                        int temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }

            return array;
        }

        static int[] Reverse(int[] array) {
            for(int i = 0; i < array.Length / 2; i++) {
                int temp = array[i];
                array[i] = array[array.Length - i - 1];
                array[array.Length - i - 1] = temp;
            }

            return array;
        }
        
        static int IndexOf(int[] array, int lookFor) {
            for (int i = 0; i < array.Length; i++) {
                if (array[i] == lookFor) {
                    return i;
                }
            }

            return -1;
        }

        static int LastIndexOf(int[] array, int lookFor) {
            for(int i = array.Length - 1; i >= 0; i--) {
                if (array[i] == lookFor) {
                    return i;
                }
            }

            return -1;
        }

        static int[] ResizeArray(int[] array, int newSize) {
            int[] newArr = new int[newSize];

            for (int i = 0; i < (array.Length <= newSize ? array.Length : newSize); i++) {
                newArr[i] = array[i];
            }

            return newArr;
        }

        static int[] FindAllOddElementsInArray(int[] array) {
            
            int countOdd = 0;

            for(int i = 0; i < array.Length; i++) {
                if (array[i] % 2 != 0) {
                    countOdd++;
                }
            }

            int countToAddElement = 0;
            int[] oddElementArray = new int[countOdd];

            for(int i = 0; i < array.Length; i++) {
                if (array[i] % 2 != 0) {
                    oddElementArray[countToAddElement] = array[i];
                    countToAddElement++;
                }
            }

            return oddElementArray;
        }

        static int[] RemoveAt(int[] array, int elementIndex) {

            if (elementIndex > array.Length - 1) return array;

            for (int i = elementIndex; i < array.Length - 1; i++) {
                int temp = array[i + 1];
                array[i + 1] = array[i];
                array[i] = temp;
            }



            int[] resizedArray = ResizeArray(array, array.Length - 1);

            return resizedArray;
        }


        static int[] Remove(int[] array, int element) {
            int indexOfElement = -1;
            
            for(int i = 0; i < array.Length; i++) {
                if (array[i] == element) {
                    indexOfElement = i;
                    break;
                }
            }

            if (indexOfElement == -1) return array;

            int[] newArray = new int[array.Length - 1];

            for(int i = 0; i < newArray.Length; i++) {
                if(i < indexOfElement) {
                    newArray[i] = array[i];
                } else {
                    newArray[i] = array[i + 1];
                }
            }

            return newArray;
        }

        static bool Contains(int[] array, int element) {
            for(int i = 0; i < array.Length; i++) {
                if (array[i] == element) {
                    return true;
                }
            }

            return false;
        }
     }
}
