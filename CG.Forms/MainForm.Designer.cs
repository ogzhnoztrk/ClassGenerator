namespace CG.Forms
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.layoutDbConnectionControl = new DevExpress.XtraLayout.LayoutControl();
            this.btn_Connect = new DevExpress.XtraEditors.SimpleButton();
            this.chcbox_RememberMe = new DevExpress.XtraEditors.CheckEdit();
            this.txt_ServerConnString = new DevExpress.XtraEditors.TextEdit();
            this.layoutDbConnectionControlGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutClassOutputControl = new DevExpress.XtraLayout.LayoutControl();
            this.layoutClassOutpuControlGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutTableSelectControl = new DevExpress.XtraLayout.LayoutControl();
            this.btn_Olustur = new DevExpress.XtraEditors.SimpleButton();
            this.listBox_Tables = new DevExpress.XtraEditors.ListBoxControl();
            this.btn_GetTables = new DevExpress.XtraEditors.SimpleButton();
            this.listBox_DataBases = new DevExpress.XtraEditors.ListBoxControl();
            this.layoutTableSelectControlGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtBox_GeneratedClass = new System.Windows.Forms.RichTextBox();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDbConnectionControl)).BeginInit();
            this.layoutDbConnectionControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chcbox_RememberMe.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ServerConnString.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDbConnectionControlGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutClassOutputControl)).BeginInit();
            this.layoutClassOutputControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutClassOutpuControlGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTableSelectControl)).BeginInit();
            this.layoutTableSelectControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.listBox_Tables)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.listBox_DataBases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTableSelectControlGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutDbConnectionControl
            // 
            this.layoutDbConnectionControl.Controls.Add(this.btn_Connect);
            this.layoutDbConnectionControl.Controls.Add(this.chcbox_RememberMe);
            this.layoutDbConnectionControl.Controls.Add(this.txt_ServerConnString);
            this.layoutDbConnectionControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutDbConnectionControl.Location = new System.Drawing.Point(0, 0);
            this.layoutDbConnectionControl.Name = "layoutDbConnectionControl";
            this.layoutDbConnectionControl.Root = this.layoutDbConnectionControlGroup;
            this.layoutDbConnectionControl.Size = new System.Drawing.Size(796, 113);
            this.layoutDbConnectionControl.TabIndex = 0;
            this.layoutDbConnectionControl.Text = "layoutControl1";
            // 
            // btn_Connect
            // 
            this.btn_Connect.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Connect.ImageOptions.SvgImage")));
            this.btn_Connect.Location = new System.Drawing.Point(565, 36);
            this.btn_Connect.Name = "btn_Connect";
            this.btn_Connect.Size = new System.Drawing.Size(219, 38);
            this.btn_Connect.StyleController = this.layoutDbConnectionControl;
            this.btn_Connect.TabIndex = 8;
            this.btn_Connect.Text = "Bağlan";
            this.btn_Connect.Click += new System.EventHandler(this.btn_Connect_Click);
            // 
            // chcbox_RememberMe
            // 
            this.chcbox_RememberMe.Location = new System.Drawing.Point(12, 36);
            this.chcbox_RememberMe.Name = "chcbox_RememberMe";
            this.chcbox_RememberMe.Properties.Caption = "Hatırla";
            this.chcbox_RememberMe.Properties.ContentAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.chcbox_RememberMe.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            this.chcbox_RememberMe.Size = new System.Drawing.Size(549, 19);
            this.chcbox_RememberMe.StyleController = this.layoutDbConnectionControl;
            this.chcbox_RememberMe.TabIndex = 7;
            // 
            // txt_ServerConnString
            // 
            this.txt_ServerConnString.Location = new System.Drawing.Point(105, 12);
            this.txt_ServerConnString.Name = "txt_ServerConnString";
            this.txt_ServerConnString.Size = new System.Drawing.Size(679, 20);
            this.txt_ServerConnString.StyleController = this.layoutDbConnectionControl;
            this.txt_ServerConnString.TabIndex = 4;
            // 
            // layoutDbConnectionControlGroup
            // 
            this.layoutDbConnectionControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutDbConnectionControlGroup.GroupBordersVisible = false;
            this.layoutDbConnectionControlGroup.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem5,
            this.layoutControlItem4});
            this.layoutDbConnectionControlGroup.Name = "layoutDbConnectionControlGroup";
            this.layoutDbConnectionControlGroup.Size = new System.Drawing.Size(796, 113);
            this.layoutDbConnectionControlGroup.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txt_ServerConnString;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(776, 24);
            this.layoutControlItem1.Text = "Conncetion String:";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(89, 13);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.btn_Connect;
            this.layoutControlItem5.Location = new System.Drawing.Point(553, 24);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(223, 69);
            this.layoutControlItem5.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.chcbox_RememberMe;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(553, 69);
            this.layoutControlItem4.TextVisible = false;
            // 
            // layoutClassOutputControl
            // 
            this.layoutClassOutputControl.Controls.Add(this.txtBox_GeneratedClass);
            this.layoutClassOutputControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.layoutClassOutputControl.Location = new System.Drawing.Point(0, 293);
            this.layoutClassOutputControl.Name = "layoutClassOutputControl";
            this.layoutClassOutputControl.Root = this.layoutClassOutpuControlGroup;
            this.layoutClassOutputControl.Size = new System.Drawing.Size(796, 483);
            this.layoutClassOutputControl.TabIndex = 1;
            this.layoutClassOutputControl.Text = "layoutControl2";
            // 
            // layoutClassOutpuControlGroup
            // 
            this.layoutClassOutpuControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutClassOutpuControlGroup.GroupBordersVisible = false;
            this.layoutClassOutpuControlGroup.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem8});
            this.layoutClassOutpuControlGroup.Name = "layoutClassOutpuControlGroup";
            this.layoutClassOutpuControlGroup.Size = new System.Drawing.Size(796, 483);
            this.layoutClassOutpuControlGroup.TextVisible = false;
            // 
            // layoutTableSelectControl
            // 
            this.layoutTableSelectControl.Controls.Add(this.btn_Olustur);
            this.layoutTableSelectControl.Controls.Add(this.listBox_Tables);
            this.layoutTableSelectControl.Controls.Add(this.btn_GetTables);
            this.layoutTableSelectControl.Controls.Add(this.listBox_DataBases);
            this.layoutTableSelectControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTableSelectControl.Location = new System.Drawing.Point(0, 113);
            this.layoutTableSelectControl.Name = "layoutTableSelectControl";
            this.layoutTableSelectControl.Root = this.layoutTableSelectControlGroup;
            this.layoutTableSelectControl.Size = new System.Drawing.Size(796, 180);
            this.layoutTableSelectControl.TabIndex = 2;
            this.layoutTableSelectControl.Text = "layoutControl3";
            // 
            // btn_Olustur
            // 
            this.btn_Olustur.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.btn_Olustur.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Olustur.ImageOptions.Image")));
            this.btn_Olustur.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.btn_Olustur.Location = new System.Drawing.Point(356, 113);
            this.btn_Olustur.MaximumSize = new System.Drawing.Size(100, 200);
            this.btn_Olustur.Name = "btn_Olustur";
            this.btn_Olustur.Size = new System.Drawing.Size(84, 55);
            this.btn_Olustur.StyleController = this.layoutTableSelectControl;
            this.btn_Olustur.TabIndex = 7;
            this.btn_Olustur.Text = "Convert";
            this.btn_Olustur.Click += new System.EventHandler(this.btn_Olustur_Click);
            // 
            // listBox_Tables
            // 
            this.listBox_Tables.IncrementalSearch = true;
            this.listBox_Tables.Location = new System.Drawing.Point(444, 12);
            this.listBox_Tables.MinimumSize = new System.Drawing.Size(340, 0);
            this.listBox_Tables.Name = "listBox_Tables";
            this.listBox_Tables.Size = new System.Drawing.Size(340, 156);
            this.listBox_Tables.StyleController = this.layoutTableSelectControl;
            this.listBox_Tables.TabIndex = 6;
            // 
            // btn_GetTables
            // 
            this.btn_GetTables.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_GetTables.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.btn_GetTables.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btn_GetTables.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_GetTables.ImageOptions.SvgImage")));
            this.btn_GetTables.Location = new System.Drawing.Point(356, 12);
            this.btn_GetTables.MaximumSize = new System.Drawing.Size(100, 200);
            this.btn_GetTables.Name = "btn_GetTables";
            this.btn_GetTables.Size = new System.Drawing.Size(84, 49);
            this.btn_GetTables.StyleController = this.layoutTableSelectControl;
            this.btn_GetTables.TabIndex = 5;
            this.btn_GetTables.Click += new System.EventHandler(this.btn_GetTables_Click);
            // 
            // listBox_DataBases
            // 
            this.listBox_DataBases.IncrementalSearch = true;
            this.listBox_DataBases.Location = new System.Drawing.Point(12, 12);
            this.listBox_DataBases.MinimumSize = new System.Drawing.Size(340, 0);
            this.listBox_DataBases.Name = "listBox_DataBases";
            this.listBox_DataBases.Size = new System.Drawing.Size(340, 156);
            this.listBox_DataBases.StyleController = this.layoutTableSelectControl;
            this.listBox_DataBases.TabIndex = 4;
            // 
            // layoutTableSelectControlGroup
            // 
            this.layoutTableSelectControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutTableSelectControlGroup.GroupBordersVisible = false;
            this.layoutTableSelectControlGroup.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem6,
            this.layoutControlItem7,
            this.emptySpaceItem1});
            this.layoutTableSelectControlGroup.Name = "layoutTableSelectControlGroup";
            this.layoutTableSelectControlGroup.Size = new System.Drawing.Size(796, 180);
            this.layoutTableSelectControlGroup.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.listBox_DataBases;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(344, 160);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.AppearanceItemCaptionDisabled.Options.UseTextOptions = true;
            this.layoutControlItem3.AppearanceItemCaptionDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.layoutControlItem3.AppearanceItemCaptionDisabled.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.layoutControlItem3.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.layoutControlItem3.Control = this.btn_GetTables;
            this.layoutControlItem3.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.layoutControlItem3.Location = new System.Drawing.Point(344, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(88, 53);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.listBox_Tables;
            this.layoutControlItem6.Location = new System.Drawing.Point(432, 0);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(344, 160);
            this.layoutControlItem6.TextVisible = false;
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.Control = this.btn_Olustur;
            this.layoutControlItem7.Location = new System.Drawing.Point(344, 101);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(88, 59);
            this.layoutControlItem7.TextVisible = false;
            // 
            // txtBox_GeneratedClass
            // 
            this.txtBox_GeneratedClass.Location = new System.Drawing.Point(12, 12);
            this.txtBox_GeneratedClass.Name = "txtBox_GeneratedClass";
            this.txtBox_GeneratedClass.Size = new System.Drawing.Size(772, 459);
            this.txtBox_GeneratedClass.TabIndex = 4;
            this.txtBox_GeneratedClass.Text = "";
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.Control = this.txtBox_GeneratedClass;
            this.layoutControlItem8.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(776, 463);
            this.layoutControlItem8.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.Location = new System.Drawing.Point(344, 53);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(88, 48);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 776);
            this.Controls.Add(this.layoutTableSelectControl);
            this.Controls.Add(this.layoutClassOutputControl);
            this.Controls.Add(this.layoutDbConnectionControl);
            this.IconOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("MainForm.IconOptions.LargeImage")));
            this.Name = "MainForm";
            this.Text = "Sql To C# Convert";
            ((System.ComponentModel.ISupportInitialize)(this.layoutDbConnectionControl)).EndInit();
            this.layoutDbConnectionControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chcbox_RememberMe.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ServerConnString.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDbConnectionControlGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutClassOutputControl)).EndInit();
            this.layoutClassOutputControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutClassOutpuControlGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTableSelectControl)).EndInit();
            this.layoutTableSelectControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.listBox_Tables)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.listBox_DataBases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTableSelectControlGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutDbConnectionControl;
        private DevExpress.XtraEditors.SimpleButton btn_Connect;
        private DevExpress.XtraEditors.CheckEdit chcbox_RememberMe;
        private DevExpress.XtraEditors.TextEdit txt_ServerConnString;
        private DevExpress.XtraLayout.LayoutControlGroup layoutDbConnectionControlGroup;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControl layoutClassOutputControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutClassOutpuControlGroup;
        private DevExpress.XtraLayout.LayoutControl layoutTableSelectControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutTableSelectControlGroup;
        private DevExpress.XtraEditors.ListBoxControl listBox_DataBases;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraEditors.ListBoxControl listBox_Tables;
        private DevExpress.XtraEditors.SimpleButton btn_GetTables;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraEditors.SimpleButton btn_Olustur;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private System.Windows.Forms.RichTextBox txtBox_GeneratedClass;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}