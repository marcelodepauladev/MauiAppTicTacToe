namespace MauiAppTicTacToe
{
    public partial class MainPage : ContentPage
    {

        string move = "X";
        int count = 0;
        bool win = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Marked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;
            

            if (move == "X")
            {
                btn.Text = "X";
                move = "O";
                count++;
            } else
            {
                btn.Text = "O";
                move = "X";
                count++;
            }

            /* Checking if X won in the 1st line */
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won in the 2st line */
            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won in the 3st line */
            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won in the 1st column */
            if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won in the 2st column */
            if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won in the 3st column */
            if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won the left transversal */
            if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if X won the right transversal */
            if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Congratulations!", "X Wins!", "OK");
                win = true;
                Empty();
            }





            /* Checking if O won in the 1st line */
            if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won in the 2st line */
            if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won in the 3st line */
            if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won in the 1st column */
            if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won in the 2st column */
            if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won in the 3st column */
            if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won the left transversal */
            if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            /* Checking if O won the right transversal */
            if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Congratulations!", "O Wins!", "OK");
                win = true;
                Empty();
            }

            if (count == 9 && win == false)
            {
                DisplayAlert("Draw!", "Nobody wins...", "OK");
                Empty();
            }
            

        } // Close metod

        void Empty()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";
                     
            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;
            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

            move = "X";
            win = false;
            count = 0;
        }

    } //Close class
} //Close namespace
