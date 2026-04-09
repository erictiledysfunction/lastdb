using System.Runtime.CompilerServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;
using System.Data.SqlClient;


namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        string connectionString = @"Server=DESKTOP-61T8ELP\SQLEXPRESS;Database=todoDB;Trusted_Connection=True;";
        public Form1()
        {
            InitializeComponent();
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTask.Text))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO Tasks (TaskName, IsCompleted, IsPinned) VALUES (@task, 0, 0)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@task", txtTask.Text);

                    cmd.ExecuteNonQuery();
                }

                txtTask.Clear();
                LoadTasks(); 
            }
            else
            {
                MessageBox.Show("Please enter a task.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LISTVIEW.SelectedItems.Count > 0)
            {
               
                ListViewItem item = LISTVIEW.SelectedItems[0];

                
                int taskId = (int)item.Tag;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM Tasks WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", taskId);

                    cmd.ExecuteNonQuery();
                }

               
                LoadTasks();
            }
            else
            {
                MessageBox.Show("Please select a task to delete.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (LISTVIEW.Items.Count > 0)
            {
                LISTVIEW.Items.Clear();
                UpdateTaskCounts();
            }
            else
            {
                MessageBox.Show("Nothing to clear.");
            }
        }

        private void clbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            LISTVIEW.View = View.Details;
            LISTVIEW.Columns.Add("Tasks", LISTVIEW.Width - 10);
            LISTVIEW.FullRowSelect = true;
            LISTVIEW.CheckBoxes = true;


            listPinned.View = View.Details;
            listPinned.Columns.Add("Pinned Tasks", listPinned.Width - 10);
            listPinned.FullRowSelect = true;
            listPinned.CheckBoxes = true;
            LoadTasks();

        }

        private void LISTVIEW_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LISTVIEW_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (e.Item.Tag == null) return; // safety check

            int taskId = (int)e.Item.Tag;
            bool isCompleted = e.Item.Checked;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Tasks SET IsCompleted = @completed WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@completed", isCompleted ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
            }

            UpdateTaskCounts();
        }
        private void UpdateTaskCounts()
        {
            int pending = 0;
            int completed = 0;

            foreach (ListViewItem item in LISTVIEW.Items)
            {
                if (item.Checked)
                    completed++;
                else
                    pending++;
            }
            foreach (ListViewItem item in listPinned.Items)
            {
                if (item.Checked)
                    completed++;
                else
                    pending++;
            }

            lblPending.Text = $"Pending: {pending}";
            lblCompleted.Text = $"Completed: {completed}";
        }


        private void LoadTasks()
        {
            LISTVIEW.Items.Clear();
            listPinned.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, TaskName, IsCompleted, IsPinned FROM Tasks";
                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ListViewItem item = new ListViewItem(reader["TaskName"].ToString());
                        item.Tag = (int)reader["Id"];

                        item.Checked = (bool)reader["IsCompleted"];

                        bool isPinned = (bool)reader["IsPinned"];
                        if (isPinned)
                        {
                          
                            listPinned.Items.Add(item);
                        }
                        else
                        {
                        
                            LISTVIEW.Items.Add(item);
                        }
                    }
                }
            }

            UpdateTaskCounts();
        }
        

        private void lblCompleted_Click(object sender, EventArgs e)
        {

        }

        private void lblPending_Click(object sender, EventArgs e)
        {

        }

        private void LISTVIEW_DoubleClick(object sender, EventArgs e)
        {
            if (LISTVIEW.SelectedItems.Count > 0)
            {
                ListViewItem item = LISTVIEW.SelectedItems[0];
                int taskId = (int)item.Tag;

              
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Tasks SET IsPinned = 1 WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", taskId);
                    cmd.ExecuteNonQuery();
                }

             
                listPinned.Items.Add((ListViewItem)item.Clone());
                LISTVIEW.Items.Remove(item);

                UpdateTaskCounts();
            }
        }

        private void listPinned_DoubleClick(object sender, EventArgs e)
        {
            if (listPinned.SelectedItems.Count > 0)
            {
                ListViewItem item = listPinned.SelectedItems[0];
                int taskId = (int)item.Tag;

              
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Tasks SET IsPinned = 0 WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", taskId);
                    cmd.ExecuteNonQuery();
                }

                LISTVIEW.Items.Add((ListViewItem)item.Clone());
                listPinned.Items.Remove(item);

                UpdateTaskCounts();
            }
        }

        private void listPinned_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listPinned_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            UpdateTaskCounts();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.DarkCyan;
        }

        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.Teal;
        }
    }
}