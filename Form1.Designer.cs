namespace SimpleTodoList
{
    partial class frmTodoList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.clbTodoList = new System.Windows.Forms.CheckedListBox();
            this.txtTask = new System.Windows.Forms.TextBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.btnRemoveCurrentTask = new System.Windows.Forms.Button();
            this.btnRemoveAllTasks = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblInProgressTasks = new System.Windows.Forms.Label();
            this.lblCompletedTasks = new System.Windows.Forms.Label();
            this.lblTotalTasks = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.btnUncheckTasks = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.gbPriority = new System.Windows.Forms.GroupBox();
            this.radHighPriority = new System.Windows.Forms.RadioButton();
            this.radMediumPriority = new System.Windows.Forms.RadioButton();
            this.radLowPriority = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.gbPriority.SuspendLayout();
            this.SuspendLayout();
            // 
            // clbTodoList
            // 
            this.clbTodoList.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbTodoList.FormattingEnabled = true;
            this.clbTodoList.HorizontalScrollbar = true;
            this.clbTodoList.Location = new System.Drawing.Point(12, 12);
            this.clbTodoList.Name = "clbTodoList";
            this.clbTodoList.Size = new System.Drawing.Size(428, 284);
            this.clbTodoList.TabIndex = 7;
            this.clbTodoList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbTodoList_ItemCheck);
            // 
            // txtTask
            // 
            this.txtTask.Location = new System.Drawing.Point(462, 23);
            this.txtTask.Name = "txtTask";
            this.txtTask.Size = new System.Drawing.Size(220, 20);
            this.txtTask.TabIndex = 0;
            this.txtTask.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTask_KeyDown);
            // 
            // btnAddTask
            // 
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Location = new System.Drawing.Point(688, 16);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(82, 32);
            this.btnAddTask.TabIndex = 2;
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.UseVisualStyleBackColor = true;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // btnRemoveCurrentTask
            // 
            this.btnRemoveCurrentTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveCurrentTask.Location = new System.Drawing.Point(12, 336);
            this.btnRemoveCurrentTask.Name = "btnRemoveCurrentTask";
            this.btnRemoveCurrentTask.Size = new System.Drawing.Size(107, 32);
            this.btnRemoveCurrentTask.TabIndex = 3;
            this.btnRemoveCurrentTask.Text = "Remove Task";
            this.btnRemoveCurrentTask.UseVisualStyleBackColor = true;
            this.btnRemoveCurrentTask.Click += new System.EventHandler(this.btnRemoveCurrentTask_Click);
            // 
            // btnRemoveAllTasks
            // 
            this.btnRemoveAllTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveAllTasks.Location = new System.Drawing.Point(162, 336);
            this.btnRemoveAllTasks.Name = "btnRemoveAllTasks";
            this.btnRemoveAllTasks.Size = new System.Drawing.Size(107, 32);
            this.btnRemoveAllTasks.TabIndex = 4;
            this.btnRemoveAllTasks.Text = "Clear List";
            this.btnRemoveAllTasks.UseVisualStyleBackColor = true;
            this.btnRemoveAllTasks.Click += new System.EventHandler(this.btnRemoveAllTasks_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.BackgroundImage = global::SimpleTodoList.Properties.Resources.To_do_list_rafiki;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.lblInProgressTasks);
            this.groupBox1.Controls.Add(this.lblCompletedTasks);
            this.groupBox1.Controls.Add(this.lblTotalTasks);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(463, 199);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(325, 239);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tasks Statistics";
            // 
            // lblInProgressTasks
            // 
            this.lblInProgressTasks.AutoSize = true;
            this.lblInProgressTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgressTasks.ForeColor = System.Drawing.Color.IndianRed;
            this.lblInProgressTasks.Location = new System.Drawing.Point(281, 105);
            this.lblInProgressTasks.Name = "lblInProgressTasks";
            this.lblInProgressTasks.Size = new System.Drawing.Size(26, 29);
            this.lblInProgressTasks.TabIndex = 10;
            this.lblInProgressTasks.Text = "0";
            // 
            // lblCompletedTasks
            // 
            this.lblCompletedTasks.AutoSize = true;
            this.lblCompletedTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedTasks.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCompletedTasks.Location = new System.Drawing.Point(281, 170);
            this.lblCompletedTasks.Name = "lblCompletedTasks";
            this.lblCompletedTasks.Size = new System.Drawing.Size(26, 29);
            this.lblCompletedTasks.TabIndex = 11;
            this.lblCompletedTasks.Text = "0";
            // 
            // lblTotalTasks
            // 
            this.lblTotalTasks.AutoSize = true;
            this.lblTotalTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTasks.ForeColor = System.Drawing.Color.IndianRed;
            this.lblTotalTasks.Location = new System.Drawing.Point(281, 40);
            this.lblTotalTasks.Name = "lblTotalTasks";
            this.lblTotalTasks.Size = new System.Drawing.Size(26, 29);
            this.lblTotalTasks.TabIndex = 9;
            this.lblTotalTasks.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.IndianRed;
            this.label3.Location = new System.Drawing.Point(148, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 24);
            this.label3.TabIndex = 10;
            this.label3.Text = "In Progress:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(151, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "Completed:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(148, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Total Tasks:";
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckAll.Location = new System.Drawing.Point(12, 385);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(107, 32);
            this.btnCheckAll.TabIndex = 5;
            this.btnCheckAll.Text = "Check All";
            this.btnCheckAll.UseVisualStyleBackColor = true;
            this.btnCheckAll.Click += new System.EventHandler(this.btnCheckAll_Click);
            // 
            // btnUncheckTasks
            // 
            this.btnUncheckTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUncheckTasks.Location = new System.Drawing.Point(162, 385);
            this.btnUncheckTasks.Name = "btnUncheckTasks";
            this.btnUncheckTasks.Size = new System.Drawing.Size(107, 32);
            this.btnUncheckTasks.TabIndex = 6;
            this.btnUncheckTasks.Text = "UnCheck All";
            this.btnUncheckTasks.UseVisualStyleBackColor = true;
            this.btnUncheckTasks.Click += new System.EventHandler(this.btnUncheckTasks_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 304);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(374, 27);
            this.progressBar1.Step = 1;
            this.progressBar1.TabIndex = 10;
            // 
            // lblPercentage
            // 
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentage.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPercentage.Location = new System.Drawing.Point(392, 304);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(48, 29);
            this.lblPercentage.TabIndex = 11;
            this.lblPercentage.Text = "0%";
            // 
            // gbPriority
            // 
            this.gbPriority.Controls.Add(this.radHighPriority);
            this.gbPriority.Controls.Add(this.radMediumPriority);
            this.gbPriority.Controls.Add(this.radLowPriority);
            this.gbPriority.Location = new System.Drawing.Point(462, 58);
            this.gbPriority.Name = "gbPriority";
            this.gbPriority.Size = new System.Drawing.Size(220, 116);
            this.gbPriority.TabIndex = 12;
            this.gbPriority.TabStop = false;
            this.gbPriority.Text = "Set Priority";
            // 
            // radHighPriority
            // 
            this.radHighPriority.AutoSize = true;
            this.radHighPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radHighPriority.ForeColor = System.Drawing.Color.Red;
            this.radHighPriority.Location = new System.Drawing.Point(48, 83);
            this.radHighPriority.Name = "radHighPriority";
            this.radHighPriority.Size = new System.Drawing.Size(97, 20);
            this.radHighPriority.TabIndex = 2;
            this.radHighPriority.TabStop = true;
            this.radHighPriority.Tag = "High";
            this.radHighPriority.Text = "High Priority";
            this.radHighPriority.UseVisualStyleBackColor = true;
            // 
            // radMediumPriority
            // 
            this.radMediumPriority.AutoSize = true;
            this.radMediumPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radMediumPriority.ForeColor = System.Drawing.Color.Olive;
            this.radMediumPriority.Location = new System.Drawing.Point(48, 56);
            this.radMediumPriority.Name = "radMediumPriority";
            this.radMediumPriority.Size = new System.Drawing.Size(117, 20);
            this.radMediumPriority.TabIndex = 1;
            this.radMediumPriority.TabStop = true;
            this.radMediumPriority.Tag = "Medium";
            this.radMediumPriority.Text = "Medium Priority";
            this.radMediumPriority.UseVisualStyleBackColor = true;
            // 
            // radLowPriority
            // 
            this.radLowPriority.AutoSize = true;
            this.radLowPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLowPriority.ForeColor = System.Drawing.Color.Green;
            this.radLowPriority.Location = new System.Drawing.Point(48, 29);
            this.radLowPriority.Name = "radLowPriority";
            this.radLowPriority.Size = new System.Drawing.Size(93, 20);
            this.radLowPriority.TabIndex = 1;
            this.radLowPriority.TabStop = true;
            this.radLowPriority.Tag = "Low";
            this.radLowPriority.Text = "Low Priority";
            this.radLowPriority.UseVisualStyleBackColor = true;
            // 
            // frmTodoList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbPriority);
            this.Controls.Add(this.lblPercentage);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnUncheckTasks);
            this.Controls.Add(this.btnCheckAll);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRemoveAllTasks);
            this.Controls.Add(this.btnRemoveCurrentTask);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.txtTask);
            this.Controls.Add(this.clbTodoList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmTodoList";
            this.Text = "Todo List";
            this.Load += new System.EventHandler(this.frmTodoList_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbPriority.ResumeLayout(false);
            this.gbPriority.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckedListBox clbTodoList;
        private System.Windows.Forms.TextBox txtTask;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnRemoveCurrentTask;
        private System.Windows.Forms.Button btnRemoveAllTasks;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblInProgressTasks;
        private System.Windows.Forms.Label lblCompletedTasks;
        private System.Windows.Forms.Label lblTotalTasks;
        private System.Windows.Forms.Button btnCheckAll;
        private System.Windows.Forms.Button btnUncheckTasks;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.GroupBox gbPriority;
        private System.Windows.Forms.RadioButton radHighPriority;
        private System.Windows.Forms.RadioButton radMediumPriority;
        private System.Windows.Forms.RadioButton radLowPriority;
    }
}

