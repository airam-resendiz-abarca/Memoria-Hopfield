using System.Numerics;

namespace MemoriaHopfield
{
    // All the code in this file is included in all platforms.
    public class matrices<T> where T : INumber<T>
    {

        private T[,] matrix;

        private uint x, y;

        public matrices()
        {
            x = 0; y = 0;
        }

        public T this[int i, int j]
        {
            get
            {
                return matrix[i, j];
            }
            set
            {
                matrix[i, j] = value;
            }
        }

        public matrices(uint x, uint y)
        {
            this.x = x;
            this.y = y;

            matrix = new T[this.x, this.y];
        }

        public static matrices<T> operator *(matrices<T> A, matrices<T> B)
        {
            if (A.y != B.x) return null;

            uint p = A.x;
            uint m = B.y;

            matrices<T> C = new matrices<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {
                    for (uint r = 0; r < A.y; r++)
                    {

                        C.matrix[i, j] += A.matrix[i, r] * B.matrix[r, j];

                    }

                }
            }

            return C;
        }

        public static matrices<T> operator *(matrices<T> A, T B)
        {
            uint p = A.x;
            uint m = A.y;

            matrices<T> C = new matrices<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {

                    C.matrix[i, j] = A.matrix[i, j] * B;

                }
            }

            return C;
        }

        public static matrices<T> operator +(matrices<T> A, matrices<T> B)
        {
            if (!sameDimension(A,B)) return null;

            uint p = A.x;
            uint m = B.y;

            matrices<T> C = new matrices<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {

                    C.matrix[i, j] = A.matrix[i, j] + B.matrix[i, j];

                }
            }

            return C;
        }



        public static bool sameDimension(matrices<T> A, matrices<T> B)
        {
            if (A.x != B.x) return false;
            if (A.y != B.y) return false;
            return true;

        }

        public override string ToString()
        {
            string tex = "";
            for (uint i = 0; i < x; i++)
            {
                for (uint j = 0; j < y; j++)
                {

                    tex += matrix[i, j].ToString() + "\t";

                }
                tex += "\n";
            }

            return tex;
        }

        public matrices<T> Transpuesta()
        {
            matrices<T> C = new matrices<T>(y, x);
            for(int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    C.matrix[j, i] = this.matrix[i, j];
                }
            }

            return C;
        }

        public static bool operator ==(matrices<T> A, matrices<T>B)
        {
            if (!sameDimension(A, B)) return false;

            for(int i = 0; i < A.x; i++)
            {
                for (int j = 0; j < A.y; j++)
                {
                    if (A[i, j] != B[i, j]) return false;
                }
            }

            return true;
        }

        public static bool operator !=(matrices<T> A, matrices<T> B)
        {
            if (!sameDimension(A, B)) return true;

            for (int i = 0; i < A.x; i++)
            {
                for (int j = 0; j < A.y; j++)
                {
                    if (A[i, j] != B[i, j]) return true;
                }
            }

            return false;
        }

    }
}
