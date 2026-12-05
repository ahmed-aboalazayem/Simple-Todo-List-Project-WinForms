using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleTodoList
{
    public partial class frmTodoList : Form
    {
        public frmTodoList()
        {
            InitializeComponent();
        }
        private void frmTodoList_Load(object sender, EventArgs e)
        {
            clbTodoList.BackColor = Color.FromArgb(245, 245, 240);
            radLowPriority.Checked = true;

            this.ActiveControl = txtTask;
        }
        private string _GetPriority()
        {
            if (radLowPriority.Checked)
                return radLowPriority.Tag.ToString();

            else if (radMediumPriority.Checked)
                return radMediumPriority.Tag.ToString();

            else if (radHighPriority.Checked)
                return radHighPriority.Tag.ToString();

            return "Low";
        }
        private void _AddTask()
        {
            string task = txtTask.Text.Trim();
            string priority = _GetPriority();

            if (string.IsNullOrWhiteSpace(task))
            {
                _PrintError("Please Enter A Task!");
                return;
            }

            clbTodoList.Items.Add($"{task} | {priority}");
            txtTask.Text = string.Empty;
            _UpdateTasksStatistics();
        }
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            _AddTask();
        }
        private bool _Confirm(string message)
        {
            DialogResult result = MessageBox.Show(
                message,
                "Confirm",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            return result == DialogResult.OK;
        }
        private void btnRemoveCurrentTask_Click(object sender, EventArgs e)
        {
            int taskIndex = clbTodoList.SelectedIndex;

            if (taskIndex == -1)
            {
                _PrintError("Please Select A Task To Remove!");
                return;
            }

            if (_Confirm($"Are You Sure You Want To Delete This Task {Environment.NewLine}'{clbTodoList.Items[taskIndex]}'?"))
            {
                clbTodoList.Items.RemoveAt(taskIndex);
                _UpdateTasksStatistics();
            }
        }
        private void btnRemoveAllTasks_Click(object sender, EventArgs e)
        {
            int numOfTasks = clbTodoList.Items.Count;
            if (numOfTasks > 0)
            {
                if (_Confirm($"Are You Sure You Want To Delete 'ALL Tasks'?"))
                {
                    clbTodoList.Items.Clear();
                    _UpdateTasksStatistics();
                }
                return;
            }

            _PrintError("There Is No Tasks Yet!");
        }
        private void _UpdateProgress(int totalTasks, int completedTasks)
        {
            if (totalTasks == 0)
            {
                progressBar1.Value = 0;
                lblPercentage.Text = "0%";
                return;
            }

            int percentage = (completedTasks * 100) / totalTasks;

            progressBar1.Value = percentage;
            lblPercentage.Text = percentage.ToString() + "%";
        }
        private void _UpdateTasksStatistics()
        {
            int totalTasks = clbTodoList.Items.Count;
            int completeTasks = clbTodoList.CheckedItems.Count;
            int inProgressTasks = totalTasks - completeTasks;

            lblCompletedTasks.Text = completeTasks.ToString();
            lblTotalTasks.Text = totalTasks.ToString();
            lblInProgressTasks.Text = inProgressTasks.ToString();

            _UpdateProgress(totalTasks, completeTasks);
        }
        private void _PrintError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void _SetAllTasksChecked(bool isChecked)
        {
            int numOfTasks = clbTodoList.Items.Count;
            if (numOfTasks == 0)
            {
                _PrintError($"There is NO tasks to {(isChecked ? "Check" : "UnCheck")}!!");
                return;
            }

            for (int i = 0; i < numOfTasks; i++)
            {
                clbTodoList.SetItemChecked(i, isChecked);
            }

            _UpdateTasksStatistics();
        }
        private void btnCheckAll_Click(object sender, EventArgs e)
        {
            _SetAllTasksChecked(true);
        }
        private void btnUncheckTasks_Click(object sender, EventArgs e)
        {
            _SetAllTasksChecked(false);
        }
        private void txtTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _AddTask();
                e.SuppressKeyPress = true;
            }

            else if (e.KeyCode == Keys.Escape)
            {
                txtTask.Text = string.Empty;
                e.SuppressKeyPress = true;
            }
        }
        private void clbTodoList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                _UpdateTasksStatistics();
            }));
        }
    }
}
