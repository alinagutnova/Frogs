using System.Windows.Forms;

namespace Frogs
{
    public partial class FormMain : Form
    {
        int swamp_size = 9;
        int[] swamp = new int[21];
        int empty_cell_id = 4;
        Bitmap frog_left, frog_right, empty_cell;

        public FormMain()
        {
            InitializeComponent();
        }

        void InitGame()
        {
            for (int i = 0; i < swamp_size / 2; i++)
            {
                swamp[i] = 1;
                swamp[i + swamp_size / 2 + 1] = 2;
            }
            swamp[swamp_size / 2] = 0;
            
            empty_cell_id = swamp_size / 2;
        }

        void DrawFrogs()
        {
            for (int i = 0; i < swamp_size; i++)
            {
                switch (swamp[i])
                {
                    case 0: dataGridViewSwamp.Rows[0].Cells[i].Value = empty_cell; break;
                    case 1: dataGridViewSwamp.Rows[0].Cells[i].Value = frog_right; break;
                    case 2: dataGridViewSwamp.Rows[0].Cells[i].Value = frog_left; break;
                }
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < swamp_size; i++)
            {
                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
                imageColumn.Width = 200;
                dataGridViewSwamp.Columns.Add(imageColumn);
            }
            Width = swamp_size * 200 + 20;
            dataGridViewSwamp.Rows[0].Height = 148;

            frog_left = new Bitmap("images/frog_left.png");
            frog_right = new Bitmap("images/frog_right.png");
            empty_cell = new Bitmap("images/empty.png");

            InitGame();
            DrawFrogs();
        }

        void JumpFrog(int frog_id)
        {
            int temp = swamp[frog_id];
            swamp[frog_id] = swamp[empty_cell_id];
            swamp[empty_cell_id] = temp;
            
            empty_cell_id = frog_id;
        }

        private void dataGridViewSwamp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            JumpFrog(e.ColumnIndex);
            DrawFrogs();
        }
    }
}
