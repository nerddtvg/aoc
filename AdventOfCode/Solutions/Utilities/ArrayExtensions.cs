
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Solutions
{
    public class ArrayExtensions
    {
        /// <summary>
        /// Converts a 2D jagged array into a 2D multi-dimensional array
        /// </summary>
        /// <typeparam name="T">Array value type</typeparam>
        /// <param name="source">Array source must be rectangular</param>
        /// <returns>A 2D multi-dimensional array</returns>
        /// <exception cref="InvalidOperationException">The provided array does not have consistent column counts</exception>
        /// <seealso cref="https://stackoverflow.com/questions/26291609/converting-jagged-array-to-2d-array-c-sharp"/>
        public static T[,] To2D<T>(T[][] source)
        {
            try
            {
                int FirstDim = source.Length;
                int SecondDim = source.GroupBy(row => row.Length).Single().Key; // throws InvalidOperationException if source is not rectangular

                var result = new T[SecondDim, FirstDim];
                for (int y = 0; y < FirstDim; ++y)
                    for (int x = 0; x < SecondDim; ++x)
                        // Note that we use x,y instead of y,x like the source array
                        result[x, y] = source[y][x];

                return result;
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException("The given jagged array is not rectangular.");
            }
        }
    }
}
