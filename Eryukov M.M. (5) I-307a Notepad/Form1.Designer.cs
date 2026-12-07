namespace NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.FileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.CreateNew = new System.Windows.Forms.ToolStripMenuItem();
            this.OpenTool = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveTool = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveAsTool = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ExitTool = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.UndoTool = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.CutTool = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyTool = new System.Windows.Forms.ToolStripMenuItem();
            this.PasteTool = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.sAllTool = new System.Windows.Forms.ToolStripMenuItem();
            this.txtBox = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenu,
            this.MenuEdit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // FileMenu
            // 
            this.FileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CreateNew,
            this.OpenTool,
            this.SaveTool,
            this.SaveAsTool,
            this.toolStripSeparator1,
            this.ExitTool});
            this.FileMenu.Name = "FileMenu";
            this.FileMenu.Size = new System.Drawing.Size(48, 20);
            this.FileMenu.Text = "Файл";
            this.FileMenu.Click += new System.EventHandler(this.fileToolStripMenuItem_Click);
            // 
            // CreateNew
            // 
            this.CreateNew.Name = "CreateNew";
            this.CreateNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.CreateNew.Size = new System.Drawing.Size(182, 22);
            this.CreateNew.Text = "Создать";
            this.CreateNew.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // OpenTool
            // 
            this.OpenTool.Name = "OpenTool";
            this.OpenTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.OpenTool.Size = new System.Drawing.Size(182, 22);
            this.OpenTool.Text = "Открыть...";
            this.OpenTool.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // SaveTool
            // 
            this.SaveTool.Name = "SaveTool";
            this.SaveTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.SaveTool.Size = new System.Drawing.Size(182, 22);
            this.SaveTool.Text = "Сохранить";
            this.SaveTool.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // SaveAsTool
            // 
            this.SaveAsTool.Name = "SaveAsTool";
            this.SaveAsTool.Size = new System.Drawing.Size(182, 22);
            this.SaveAsTool.Text = "Сохранить как...";
            this.SaveAsTool.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(179, 6);
            // 
            // ExitTool
            // 
            this.ExitTool.Name = "ExitTool";
            this.ExitTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.ExitTool.Size = new System.Drawing.Size(182, 22);
            this.ExitTool.Text = "Выход";
            this.ExitTool.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // MenuEdit
            // 
            this.MenuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.UndoTool,
            this.toolStripSeparator2,
            this.CutTool,
            this.CopyTool,
            this.PasteTool,
            this.toolStripSeparator3,
            this.sAllTool});
            this.MenuEdit.Name = "MenuEdit";
            this.MenuEdit.Size = new System.Drawing.Size(59, 20);
            this.MenuEdit.Text = "Правка";
            // 
            // UndoTool
            // 
            this.UndoTool.Name = "UndoTool";
            this.UndoTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.UndoTool.Size = new System.Drawing.Size(199, 22);
            this.UndoTool.Text = "Отменить";
            this.UndoTool.Click += new System.EventHandler(this.undoToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(196, 6);
            // 
            // CutTool
            // 
            this.CutTool.Name = "CutTool";
            this.CutTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.CutTool.Size = new System.Drawing.Size(199, 22);
            this.CutTool.Text = "Вырезать";
            this.CutTool.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            // 
            // CopyTool
            // 
            this.CopyTool.Name = "CopyTool";
            this.CopyTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.CopyTool.Size = new System.Drawing.Size(199, 22);
            this.CopyTool.Text = "Копировать";
            this.CopyTool.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // PasteTool
            // 
            this.PasteTool.Name = "PasteTool";
            this.PasteTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.PasteTool.Size = new System.Drawing.Size(199, 22);
            this.PasteTool.Text = "Вставить";
            this.PasteTool.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(196, 6);
            // 
            // sAllTool
            // 
            this.sAllTool.Name = "sAllTool";
            this.sAllTool.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.sAllTool.Size = new System.Drawing.Size(199, 22);
            this.sAllTool.Text = "Выделить всё";
            this.sAllTool.Click += new System.EventHandler(this.selectAllToolStripMenuItem_Click);
            // 
            // txtBox
            // 
            this.txtBox.AcceptsTab = true;
            this.txtBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBox.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtBox.Location = new System.Drawing.Point(0, 24);
            this.txtBox.Multiline = true;
            this.txtBox.Name = "txtBox";
            this.txtBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtBox.Size = new System.Drawing.Size(800, 576);
            this.txtBox.TabIndex = 1;
            this.txtBox.WordWrap = false;
            this.txtBox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.txtBox);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Безымянный - Блокнот";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem FileMenu;
        private System.Windows.Forms.ToolStripMenuItem CreateNew;
        private System.Windows.Forms.ToolStripMenuItem OpenTool;
        private System.Windows.Forms.ToolStripMenuItem SaveTool;
        private System.Windows.Forms.ToolStripMenuItem SaveAsTool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ExitTool;
        private System.Windows.Forms.ToolStripMenuItem MenuEdit;
        private System.Windows.Forms.ToolStripMenuItem UndoTool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem CutTool;
        private System.Windows.Forms.ToolStripMenuItem CopyTool;
        private System.Windows.Forms.ToolStripMenuItem PasteTool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem sAllTool;
        private System.Windows.Forms.TextBox txtBox;
    }
}