using System.Diagnostics;
using System.Runtime.InteropServices.ObjectiveC;

namespace MemoriaHopfield
{
    public partial class MainPage : ContentPage
    {
        public matrices<int> Memoria;

        private int noPatron
        {
            get
            {
                try { return int.Parse(NoPatron.Text); }
                catch { return 0; }
            }
            set
            {
                NoPatron.Text = value.ToString();
            }
        }

        private int tamPatron
        {
            get
            {
                try { return int.Parse(TamPatron.Text); }
                catch { return 0; }
            }
            set
            {
                TamPatron.Text = value.ToString();
            }
        }

        public MainPage()
        {

            InitializeComponent();
            Memoria = new matrices<int>();

        }

        private void onGenUI(object sender, EventArgs e)
        {
            create_GUI(inputMemoria);
        }

        private void create_GUI(HorizontalStackLayout stack)
        {
            stack.Children.Clear();
            for(int j = 0; j < noPatron; j++)
            {
                VerticalStackLayout layout = new VerticalStackLayout
                {
                    Spacing = 5,
                    BackgroundColor = Colors.LightGray

                };
                for (int i = 0; i < tamPatron; i++)
                {

                    layout.Children.Add(create_Entry());
                }
                stack.Children.Add(layout);
            }
            
        }

        private Entry create_Entry()
        {
            Entry nuevo = new Entry
            {
                
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Colors.Gray,
                TextColor = Colors.White,
                HeightRequest = 50
                

            };
            return nuevo;

        }

        private void onGenMatrices(object sender, EventArgs e)
        {
            generarMatrices();
            genRecuperacion();
        }
        private void generarMatrices() { 
            Memoria = new matrices<int>((uint)tamPatron,(uint)tamPatron);
            individuales.Text = "";
            for(int i = 0; i < noPatron; i++)
            {
                VerticalStackLayout vector = (VerticalStackLayout)inputMemoria.Children[i];

                matrices<int> vec1 = vectorEntry(vector);

                matrices<int> matriz = zeroDiag(vec1 * vec1.Transpuesta());
                individuales.Text += $"\n___Patron {i}___\n" + matriz.ToString();

                Memoria = Memoria + matriz;
            }

            general.Text = "";
            general.Text = "___Memoria Hopfield___\n\n" + Memoria.ToString();
        }

        private matrices<int> vectorEntry(VerticalStackLayout stack)
        {
            matrices<int> vec = new matrices<int>((uint)tamPatron, 1);

            int j = 0;
            foreach (Entry entrada in stack)
            {
                int val = (entrada.Text == "1") ? 1 : -1;
                vec[j, 0] = val;
                j++;
            }

            return vec;
        }

        private matrices<int> zeroDiag(matrices<int> C)
        {
            for(int i = 0; i < tamPatron; i++)
            {
                C[i, i] = 0;
            }

            return C;
        }

        private void genRecuperacion() 
        {
            recuperados.Text = "";
            for (int i = 0; i < noPatron; i++)
            {
                VerticalStackLayout vector = (VerticalStackLayout)inputMemoria.Children[i];

                matrices<int> vec1 = vectorEntry(vector);

                matrices<int> matriz = normVector(Memoria * vec1);
                bool nose = (vec1 == matriz);
                recuperados.Text += (vec1 == matriz) ? 
                    ($"\n___Patron {i} Recuperado___\n" + matriz.ToString()) :
                    ($"\n___Patron {i} No Recuperado___\n" + matriz.ToString());

            }
        } 

        private matrices<int> normVector(matrices<int> A)
        {
            matrices<int> C = new matrices<int>((uint)tamPatron, 1);
            for(int i = 0; i < tamPatron; i++)
            {
                C[i, 0] = (A[i, 0] > 0) ? 1 : -1;
            }

            return C;
        }


    }

}
