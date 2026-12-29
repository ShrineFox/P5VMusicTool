namespace P5VMusicTool
{
    partial class P5VMusicTool
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P5VMusicTool));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newProjectToolStripMenuItem = new ToolStripMenuItem();
            loadProjectToolStripMenuItem = new ToolStripMenuItem();
            saveProjectToolStripMenuItem = new ToolStripMenuItem();
            generateBGMToolStripMenuItem = new ToolStripMenuItem();
            setExtractedBGMPathToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            addCollectionToolStripMenuItem = new ToolStripMenuItem();
            removeCollectionToolStripMenuItem = new ToolStripMenuItem();
            addSongToolStripMenuItem = new ToolStripMenuItem();
            removeSongToolStripMenuItem = new ToolStripMenuItem();
            addDestinationToolStripMenuItem = new ToolStripMenuItem();
            removeDestinationToolStripMenuItem = new ToolStripMenuItem();
            addDestToCurrentSongToolStripMenuItem = new ToolStripMenuItem();
            removeDestFromCurrentSongToolStripMenuItem = new ToolStripMenuItem();
            addAllDestToDefaultsToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip = new ContextMenuStrip(components);
            addToolStripMenuItem = new ToolStripMenuItem();
            removeToolStripMenuItem = new ToolStripMenuItem();
            moveUpToolStripMenuItem = new ToolStripMenuItem();
            moveDownToolStripMenuItem = new ToolStripMenuItem();
            addDestinationToSelectedSongToolStripMenuItem = new ToolStripMenuItem();
            splitContainer1 = new SplitContainer();
            tlp_Collections = new TableLayoutPanel();
            groupBox_Songs = new GroupBox();
            listBox_Songs = new ListBox();
            groupBox_SelectedCollection = new GroupBox();
            listBox_Collections = new ListBox();
            groupBox_SelectedSongProps = new GroupBox();
            tlp_Songs = new TableLayoutPanel();
            btn_PlaySong = new Button();
            groupBox_SongDests = new GroupBox();
            listBox_SongDestinations = new ListBox();
            groupBox1 = new GroupBox();
            txt_SongName = new TextBox();
            groupBox_SongLocation = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            btn_SongLocation = new Button();
            txt_SongPath = new TextBox();
            tlp_AssignButtons = new TableLayoutPanel();
            btn_AssignToSong = new Button();
            btn_AssignToDestination = new Button();
            splitContainer2 = new SplitContainer();
            groupBox_Destinations = new GroupBox();
            listBox_Destinations = new ListBox();
            groupBox_SelectedDestinationProps = new GroupBox();
            tableLayoutPanel_Dest = new TableLayoutPanel();
            btn_PlayDestSong = new Button();
            groupBox_DestSongs = new GroupBox();
            listBox_DestinationSongs = new ListBox();
            groupBox3 = new GroupBox();
            num_CueID = new NumericUpDown();
            groupBox2 = new GroupBox();
            txt_DestCostumeName = new TextBox();
            groupBox_D = new GroupBox();
            txt_DestName = new TextBox();
            groupBox_CostumeBGM = new GroupBox();
            tlp_CostumeBGM = new TableLayoutPanel();
            chk_DestVictory = new CheckBox();
            chk_DestTalk = new CheckBox();
            chk_DestPinch = new CheckBox();
            chk_DestAmbush = new CheckBox();
            chk_DestNormal = new CheckBox();
            groupBox_WaveID = new GroupBox();
            num_WaveID = new NumericUpDown();
            menuStrip1.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tlp_Collections.SuspendLayout();
            groupBox_Songs.SuspendLayout();
            groupBox_SelectedCollection.SuspendLayout();
            groupBox_SelectedSongProps.SuspendLayout();
            tlp_Songs.SuspendLayout();
            groupBox_SongDests.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox_SongLocation.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tlp_AssignButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            groupBox_Destinations.SuspendLayout();
            groupBox_SelectedDestinationProps.SuspendLayout();
            tableLayoutPanel_Dest.SuspendLayout();
            groupBox_DestSongs.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_CueID).BeginInit();
            groupBox2.SuspendLayout();
            groupBox_D.SuspendLayout();
            groupBox_CostumeBGM.SuspendLayout();
            tlp_CostumeBGM.SuspendLayout();
            groupBox_WaveID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_WaveID).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1154, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newProjectToolStripMenuItem, loadProjectToolStripMenuItem, saveProjectToolStripMenuItem, generateBGMToolStripMenuItem, setExtractedBGMPathToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // newProjectToolStripMenuItem
            // 
            newProjectToolStripMenuItem.Name = "newProjectToolStripMenuItem";
            newProjectToolStripMenuItem.Size = new Size(256, 26);
            newProjectToolStripMenuItem.Text = "New Project";
            newProjectToolStripMenuItem.Click += NewProject_Click;
            // 
            // loadProjectToolStripMenuItem
            // 
            loadProjectToolStripMenuItem.Name = "loadProjectToolStripMenuItem";
            loadProjectToolStripMenuItem.Size = new Size(256, 26);
            loadProjectToolStripMenuItem.Text = "Load Project";
            loadProjectToolStripMenuItem.Click += LoadProject_Click;
            // 
            // saveProjectToolStripMenuItem
            // 
            saveProjectToolStripMenuItem.Name = "saveProjectToolStripMenuItem";
            saveProjectToolStripMenuItem.Size = new Size(256, 26);
            saveProjectToolStripMenuItem.Text = "Save Project";
            saveProjectToolStripMenuItem.Click += SaveProject_Click;
            // 
            // generateBGMToolStripMenuItem
            // 
            generateBGMToolStripMenuItem.Name = "generateBGMToolStripMenuItem";
            generateBGMToolStripMenuItem.Size = new Size(256, 26);
            generateBGMToolStripMenuItem.Text = "Generate BGM";
            // 
            // setExtractedBGMPathToolStripMenuItem
            // 
            setExtractedBGMPathToolStripMenuItem.Name = "setExtractedBGMPathToolStripMenuItem";
            setExtractedBGMPathToolStripMenuItem.Size = new Size(256, 26);
            setExtractedBGMPathToolStripMenuItem.Text = "Set Extracted BGM Path...";
            setExtractedBGMPathToolStripMenuItem.Click += SetExtBGMPath_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addCollectionToolStripMenuItem, removeCollectionToolStripMenuItem, addSongToolStripMenuItem, removeSongToolStripMenuItem, addDestinationToolStripMenuItem, removeDestinationToolStripMenuItem, addDestToCurrentSongToolStripMenuItem, removeDestFromCurrentSongToolStripMenuItem, addAllDestToDefaultsToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(49, 24);
            editToolStripMenuItem.Text = "Edit";
            // 
            // addCollectionToolStripMenuItem
            // 
            addCollectionToolStripMenuItem.Name = "addCollectionToolStripMenuItem";
            addCollectionToolStripMenuItem.Size = new Size(306, 26);
            addCollectionToolStripMenuItem.Text = "Add Collection";
            addCollectionToolStripMenuItem.Click += AddCollection_Click;
            // 
            // removeCollectionToolStripMenuItem
            // 
            removeCollectionToolStripMenuItem.Name = "removeCollectionToolStripMenuItem";
            removeCollectionToolStripMenuItem.Size = new Size(306, 26);
            removeCollectionToolStripMenuItem.Text = "Remove Collection";
            removeCollectionToolStripMenuItem.Click += RemoveCollection_Click;
            // 
            // addSongToolStripMenuItem
            // 
            addSongToolStripMenuItem.Name = "addSongToolStripMenuItem";
            addSongToolStripMenuItem.Size = new Size(306, 26);
            addSongToolStripMenuItem.Text = "Add Song";
            addSongToolStripMenuItem.Click += AddSong_Click;
            // 
            // removeSongToolStripMenuItem
            // 
            removeSongToolStripMenuItem.Name = "removeSongToolStripMenuItem";
            removeSongToolStripMenuItem.Size = new Size(306, 26);
            removeSongToolStripMenuItem.Text = "Remove Song";
            removeSongToolStripMenuItem.Click += RemoveSong_Click;
            // 
            // addDestinationToolStripMenuItem
            // 
            addDestinationToolStripMenuItem.Name = "addDestinationToolStripMenuItem";
            addDestinationToolStripMenuItem.Size = new Size(306, 26);
            addDestinationToolStripMenuItem.Text = "Create Destination";
            addDestinationToolStripMenuItem.Click += CreateDestination_Click;
            // 
            // removeDestinationToolStripMenuItem
            // 
            removeDestinationToolStripMenuItem.Name = "removeDestinationToolStripMenuItem";
            removeDestinationToolStripMenuItem.Size = new Size(306, 26);
            removeDestinationToolStripMenuItem.Text = "Delete Destination";
            removeDestinationToolStripMenuItem.Click += DeleteDestination_Click;
            // 
            // addDestToCurrentSongToolStripMenuItem
            // 
            addDestToCurrentSongToolStripMenuItem.Name = "addDestToCurrentSongToolStripMenuItem";
            addDestToCurrentSongToolStripMenuItem.Size = new Size(306, 26);
            addDestToCurrentSongToolStripMenuItem.Text = "Add Dest to Current Song";
            addDestToCurrentSongToolStripMenuItem.Click += AddDestToCurrentSong_Click;
            // 
            // removeDestFromCurrentSongToolStripMenuItem
            // 
            removeDestFromCurrentSongToolStripMenuItem.Name = "removeDestFromCurrentSongToolStripMenuItem";
            removeDestFromCurrentSongToolStripMenuItem.Size = new Size(306, 26);
            removeDestFromCurrentSongToolStripMenuItem.Text = "Remove Dest from Current Song";
            removeDestFromCurrentSongToolStripMenuItem.Click += RemoveDestFromCurrentSong_Click;
            // 
            // addAllDestToDefaultsToolStripMenuItem
            // 
            addAllDestToDefaultsToolStripMenuItem.Name = "addAllDestToDefaultsToolStripMenuItem";
            addAllDestToDefaultsToolStripMenuItem.Size = new Size(306, 26);
            addAllDestToDefaultsToolStripMenuItem.Text = "Add All Dest To Defaults";
            addAllDestToDefaultsToolStripMenuItem.Click += AddAllDestToDefaults_Click;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, removeToolStripMenuItem, moveUpToolStripMenuItem, moveDownToolStripMenuItem, addDestinationToSelectedSongToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(304, 124);
            contextMenuStrip.Opening += ContextMenu_Opening;
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(303, 24);
            addToolStripMenuItem.Text = "Add";
            addToolStripMenuItem.Click += Add_Click;
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(303, 24);
            removeToolStripMenuItem.Text = "Remove";
            removeToolStripMenuItem.Click += Remove_Click;
            // 
            // moveUpToolStripMenuItem
            // 
            moveUpToolStripMenuItem.Name = "moveUpToolStripMenuItem";
            moveUpToolStripMenuItem.Size = new Size(303, 24);
            moveUpToolStripMenuItem.Text = "Move Up";
            moveUpToolStripMenuItem.Click += MoveUp_Click;
            // 
            // moveDownToolStripMenuItem
            // 
            moveDownToolStripMenuItem.Name = "moveDownToolStripMenuItem";
            moveDownToolStripMenuItem.Size = new Size(303, 24);
            moveDownToolStripMenuItem.Text = "Move Down";
            moveDownToolStripMenuItem.Click += MoveDown_Click;
            // 
            // addDestinationToSelectedSongToolStripMenuItem
            // 
            addDestinationToSelectedSongToolStripMenuItem.Name = "addDestinationToSelectedSongToolStripMenuItem";
            addDestinationToSelectedSongToolStripMenuItem.Size = new Size(303, 24);
            addDestinationToSelectedSongToolStripMenuItem.Text = "Add Destination to Selected Song";
            addDestinationToSelectedSongToolStripMenuItem.Click += AddDestinationToSelectedSong_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 28);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tlp_Collections);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1154, 607);
            splitContainer1.SplitterDistance = 384;
            splitContainer1.TabIndex = 1;
            // 
            // tlp_Collections
            // 
            tlp_Collections.ColumnCount = 3;
            tlp_Collections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlp_Collections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlp_Collections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlp_Collections.Controls.Add(groupBox_Songs, 1, 0);
            tlp_Collections.Controls.Add(groupBox_SelectedCollection, 0, 0);
            tlp_Collections.Controls.Add(groupBox_SelectedSongProps, 0, 1);
            tlp_Collections.Controls.Add(tlp_AssignButtons, 2, 0);
            tlp_Collections.Dock = DockStyle.Fill;
            tlp_Collections.Location = new Point(0, 0);
            tlp_Collections.Name = "tlp_Collections";
            tlp_Collections.RowCount = 2;
            tlp_Collections.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlp_Collections.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlp_Collections.Size = new Size(384, 607);
            tlp_Collections.TabIndex = 0;
            // 
            // groupBox_Songs
            // 
            groupBox_Songs.Controls.Add(listBox_Songs);
            groupBox_Songs.Dock = DockStyle.Fill;
            groupBox_Songs.Location = new Point(137, 3);
            groupBox_Songs.Name = "groupBox_Songs";
            groupBox_Songs.Size = new Size(205, 267);
            groupBox_Songs.TabIndex = 2;
            groupBox_Songs.TabStop = false;
            groupBox_Songs.Text = "Selected Song";
            // 
            // listBox_Songs
            // 
            listBox_Songs.ContextMenuStrip = contextMenuStrip;
            listBox_Songs.Dock = DockStyle.Fill;
            listBox_Songs.FormattingEnabled = true;
            listBox_Songs.Location = new Point(3, 23);
            listBox_Songs.Name = "listBox_Songs";
            listBox_Songs.Size = new Size(199, 241);
            listBox_Songs.TabIndex = 1;
            listBox_Songs.SelectedIndexChanged += Song_SelectedIndexChanged;
            listBox_Songs.KeyDown += ListBox_KeyDown;
            // 
            // groupBox_SelectedCollection
            // 
            groupBox_SelectedCollection.Controls.Add(listBox_Collections);
            groupBox_SelectedCollection.Dock = DockStyle.Fill;
            groupBox_SelectedCollection.Location = new Point(3, 3);
            groupBox_SelectedCollection.Name = "groupBox_SelectedCollection";
            groupBox_SelectedCollection.Size = new Size(128, 267);
            groupBox_SelectedCollection.TabIndex = 2;
            groupBox_SelectedCollection.TabStop = false;
            groupBox_SelectedCollection.Text = "Collections";
            // 
            // listBox_Collections
            // 
            listBox_Collections.ContextMenuStrip = contextMenuStrip;
            listBox_Collections.Dock = DockStyle.Fill;
            listBox_Collections.FormattingEnabled = true;
            listBox_Collections.Location = new Point(3, 23);
            listBox_Collections.Name = "listBox_Collections";
            listBox_Collections.Size = new Size(122, 241);
            listBox_Collections.TabIndex = 0;
            listBox_Collections.SelectedIndexChanged += Collection_SelectedIndexChanged;
            listBox_Collections.KeyDown += ListBox_KeyDown;
            // 
            // groupBox_SelectedSongProps
            // 
            tlp_Collections.SetColumnSpan(groupBox_SelectedSongProps, 2);
            groupBox_SelectedSongProps.Controls.Add(tlp_Songs);
            groupBox_SelectedSongProps.Dock = DockStyle.Fill;
            groupBox_SelectedSongProps.Location = new Point(3, 276);
            groupBox_SelectedSongProps.Name = "groupBox_SelectedSongProps";
            groupBox_SelectedSongProps.Size = new Size(339, 328);
            groupBox_SelectedSongProps.TabIndex = 0;
            groupBox_SelectedSongProps.TabStop = false;
            groupBox_SelectedSongProps.Text = "Song Properties";
            // 
            // tlp_Songs
            // 
            tlp_Songs.ColumnCount = 2;
            tlp_Songs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp_Songs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp_Songs.Controls.Add(btn_PlaySong, 0, 1);
            tlp_Songs.Controls.Add(groupBox_SongDests, 1, 0);
            tlp_Songs.Controls.Add(groupBox1, 0, 0);
            tlp_Songs.Controls.Add(groupBox_SongLocation, 0, 2);
            tlp_Songs.Dock = DockStyle.Fill;
            tlp_Songs.Location = new Point(3, 23);
            tlp_Songs.Name = "tlp_Songs";
            tlp_Songs.RowCount = 3;
            tlp_Songs.RowStyles.Add(new RowStyle(SizeType.Percent, 33.4448128F));
            tlp_Songs.RowStyles.Add(new RowStyle(SizeType.Percent, 33.4448128F));
            tlp_Songs.RowStyles.Add(new RowStyle(SizeType.Percent, 33.11037F));
            tlp_Songs.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlp_Songs.Size = new Size(333, 302);
            tlp_Songs.TabIndex = 1;
            // 
            // btn_PlaySong
            // 
            btn_PlaySong.Dock = DockStyle.Fill;
            btn_PlaySong.Location = new Point(3, 104);
            btn_PlaySong.Name = "btn_PlaySong";
            btn_PlaySong.Size = new Size(160, 95);
            btn_PlaySong.TabIndex = 4;
            btn_PlaySong.Text = "▶ Play New Song";
            btn_PlaySong.UseVisualStyleBackColor = true;
            btn_PlaySong.Click += PlayNewSong_Click;
            // 
            // groupBox_SongDests
            // 
            groupBox_SongDests.Controls.Add(listBox_SongDestinations);
            groupBox_SongDests.Dock = DockStyle.Fill;
            groupBox_SongDests.Location = new Point(169, 3);
            groupBox_SongDests.Name = "groupBox_SongDests";
            tlp_Songs.SetRowSpan(groupBox_SongDests, 2);
            groupBox_SongDests.Size = new Size(161, 196);
            groupBox_SongDests.TabIndex = 1;
            groupBox_SongDests.TabStop = false;
            groupBox_SongDests.Text = "Destinations Set";
            // 
            // listBox_SongDestinations
            // 
            listBox_SongDestinations.ContextMenuStrip = contextMenuStrip;
            listBox_SongDestinations.Dock = DockStyle.Fill;
            listBox_SongDestinations.FormattingEnabled = true;
            listBox_SongDestinations.Location = new Point(3, 23);
            listBox_SongDestinations.Name = "listBox_SongDestinations";
            listBox_SongDestinations.Size = new Size(155, 170);
            listBox_SongDestinations.TabIndex = 2;
            listBox_SongDestinations.DoubleClick += SongDestinations_DoubleClick;
            listBox_SongDestinations.KeyDown += ListBox_KeyDown;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_SongName);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(160, 95);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Song Name";
            // 
            // txt_SongName
            // 
            txt_SongName.Dock = DockStyle.Fill;
            txt_SongName.Location = new Point(3, 23);
            txt_SongName.Name = "txt_SongName";
            txt_SongName.Size = new Size(154, 27);
            txt_SongName.TabIndex = 0;
            // 
            // groupBox_SongLocation
            // 
            tlp_Songs.SetColumnSpan(groupBox_SongLocation, 2);
            groupBox_SongLocation.Controls.Add(tableLayoutPanel2);
            groupBox_SongLocation.Dock = DockStyle.Fill;
            groupBox_SongLocation.Location = new Point(3, 205);
            groupBox_SongLocation.Name = "groupBox_SongLocation";
            groupBox_SongLocation.Size = new Size(327, 94);
            groupBox_SongLocation.TabIndex = 3;
            groupBox_SongLocation.TabStop = false;
            groupBox_SongLocation.Text = "Song Location";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.56778F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.43222F));
            tableLayoutPanel2.Controls.Add(btn_SongLocation, 1, 0);
            tableLayoutPanel2.Controls.Add(txt_SongPath, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 23);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(321, 68);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btn_SongLocation
            // 
            btn_SongLocation.Dock = DockStyle.Fill;
            btn_SongLocation.Location = new Point(258, 3);
            btn_SongLocation.Name = "btn_SongLocation";
            btn_SongLocation.Size = new Size(60, 62);
            btn_SongLocation.TabIndex = 3;
            btn_SongLocation.Text = "...";
            btn_SongLocation.UseVisualStyleBackColor = true;
            // 
            // txt_SongPath
            // 
            txt_SongPath.Dock = DockStyle.Fill;
            txt_SongPath.Location = new Point(3, 3);
            txt_SongPath.Name = "txt_SongPath";
            txt_SongPath.Size = new Size(249, 27);
            txt_SongPath.TabIndex = 2;
            // 
            // tlp_AssignButtons
            // 
            tlp_AssignButtons.ColumnCount = 1;
            tlp_AssignButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp_AssignButtons.Controls.Add(btn_AssignToSong, 0, 1);
            tlp_AssignButtons.Controls.Add(btn_AssignToDestination, 0, 0);
            tlp_AssignButtons.Dock = DockStyle.Fill;
            tlp_AssignButtons.Location = new Point(348, 3);
            tlp_AssignButtons.Name = "tlp_AssignButtons";
            tlp_AssignButtons.RowCount = 2;
            tlp_AssignButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlp_AssignButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlp_AssignButtons.Size = new Size(33, 267);
            tlp_AssignButtons.TabIndex = 2;
            // 
            // btn_AssignToSong
            // 
            btn_AssignToSong.Dock = DockStyle.Fill;
            btn_AssignToSong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_AssignToSong.Location = new Point(3, 136);
            btn_AssignToSong.Name = "btn_AssignToSong";
            btn_AssignToSong.Size = new Size(27, 128);
            btn_AssignToSong.TabIndex = 1;
            btn_AssignToSong.Text = "⇐";
            btn_AssignToSong.UseVisualStyleBackColor = true;
            btn_AssignToSong.Click += AssignDestToSong_Click;
            // 
            // btn_AssignToDestination
            // 
            btn_AssignToDestination.Dock = DockStyle.Fill;
            btn_AssignToDestination.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_AssignToDestination.Location = new Point(3, 3);
            btn_AssignToDestination.Name = "btn_AssignToDestination";
            btn_AssignToDestination.Size = new Size(27, 127);
            btn_AssignToDestination.TabIndex = 0;
            btn_AssignToDestination.Text = "⇒";
            btn_AssignToDestination.UseVisualStyleBackColor = true;
            btn_AssignToDestination.Click += AssignSongToDest_Click;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(groupBox_Destinations);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(groupBox_SelectedDestinationProps);
            splitContainer2.Size = new Size(766, 607);
            splitContainer2.SplitterDistance = 254;
            splitContainer2.TabIndex = 1;
            // 
            // groupBox_Destinations
            // 
            groupBox_Destinations.Controls.Add(listBox_Destinations);
            groupBox_Destinations.Dock = DockStyle.Fill;
            groupBox_Destinations.Location = new Point(0, 0);
            groupBox_Destinations.Name = "groupBox_Destinations";
            groupBox_Destinations.Size = new Size(254, 607);
            groupBox_Destinations.TabIndex = 2;
            groupBox_Destinations.TabStop = false;
            groupBox_Destinations.Text = "Selected Destination";
            // 
            // listBox_Destinations
            // 
            listBox_Destinations.ContextMenuStrip = contextMenuStrip;
            listBox_Destinations.Dock = DockStyle.Fill;
            listBox_Destinations.FormattingEnabled = true;
            listBox_Destinations.Location = new Point(3, 23);
            listBox_Destinations.Name = "listBox_Destinations";
            listBox_Destinations.Size = new Size(248, 581);
            listBox_Destinations.TabIndex = 1;
            listBox_Destinations.SelectedIndexChanged += Destinations_SelectedIndexChanged;
            listBox_Destinations.KeyDown += ListBox_KeyDown;
            // 
            // groupBox_SelectedDestinationProps
            // 
            groupBox_SelectedDestinationProps.Controls.Add(tableLayoutPanel_Dest);
            groupBox_SelectedDestinationProps.Dock = DockStyle.Fill;
            groupBox_SelectedDestinationProps.Location = new Point(0, 0);
            groupBox_SelectedDestinationProps.Name = "groupBox_SelectedDestinationProps";
            groupBox_SelectedDestinationProps.Size = new Size(508, 607);
            groupBox_SelectedDestinationProps.TabIndex = 2;
            groupBox_SelectedDestinationProps.TabStop = false;
            groupBox_SelectedDestinationProps.Text = "Destination Properties";
            // 
            // tableLayoutPanel_Dest
            // 
            tableLayoutPanel_Dest.ColumnCount = 2;
            tableLayoutPanel_Dest.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_Dest.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_Dest.Controls.Add(btn_PlayDestSong, 0, 3);
            tableLayoutPanel_Dest.Controls.Add(groupBox_DestSongs, 1, 2);
            tableLayoutPanel_Dest.Controls.Add(groupBox3, 0, 1);
            tableLayoutPanel_Dest.Controls.Add(groupBox2, 1, 0);
            tableLayoutPanel_Dest.Controls.Add(groupBox_D, 0, 0);
            tableLayoutPanel_Dest.Controls.Add(groupBox_CostumeBGM, 0, 2);
            tableLayoutPanel_Dest.Controls.Add(groupBox_WaveID, 1, 1);
            tableLayoutPanel_Dest.Dock = DockStyle.Fill;
            tableLayoutPanel_Dest.Location = new Point(3, 23);
            tableLayoutPanel_Dest.Name = "tableLayoutPanel_Dest";
            tableLayoutPanel_Dest.RowCount = 3;
            tableLayoutPanel_Dest.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel_Dest.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel_Dest.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_Dest.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel_Dest.Size = new Size(502, 581);
            tableLayoutPanel_Dest.TabIndex = 0;
            // 
            // btn_PlayDestSong
            // 
            btn_PlayDestSong.Dock = DockStyle.Fill;
            btn_PlayDestSong.Location = new Point(3, 467);
            btn_PlayDestSong.Name = "btn_PlayDestSong";
            btn_PlayDestSong.Size = new Size(245, 111);
            btn_PlayDestSong.TabIndex = 8;
            btn_PlayDestSong.Text = "▶ Play Original P5 Track";
            btn_PlayDestSong.UseVisualStyleBackColor = true;
            btn_PlayDestSong.Click += PlayOGP5Track_Click;
            // 
            // groupBox_DestSongs
            // 
            groupBox_DestSongs.Controls.Add(listBox_DestinationSongs);
            groupBox_DestSongs.Dock = DockStyle.Fill;
            groupBox_DestSongs.Location = new Point(254, 177);
            groupBox_DestSongs.Name = "groupBox_DestSongs";
            tableLayoutPanel_Dest.SetRowSpan(groupBox_DestSongs, 2);
            groupBox_DestSongs.Size = new Size(245, 401);
            groupBox_DestSongs.TabIndex = 7;
            groupBox_DestSongs.TabStop = false;
            groupBox_DestSongs.Text = "Songs Assigned";
            // 
            // listBox_DestinationSongs
            // 
            listBox_DestinationSongs.ContextMenuStrip = contextMenuStrip;
            listBox_DestinationSongs.Dock = DockStyle.Fill;
            listBox_DestinationSongs.FormattingEnabled = true;
            listBox_DestinationSongs.Location = new Point(3, 23);
            listBox_DestinationSongs.Name = "listBox_DestinationSongs";
            listBox_DestinationSongs.Size = new Size(239, 375);
            listBox_DestinationSongs.TabIndex = 2;
            listBox_DestinationSongs.DoubleClick += DestinationSongs_DoubleClick;
            listBox_DestinationSongs.KeyDown += ListBox_KeyDown;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(num_CueID);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(3, 90);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(245, 81);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Cue ID";
            // 
            // num_CueID
            // 
            num_CueID.Dock = DockStyle.Fill;
            num_CueID.Location = new Point(3, 23);
            num_CueID.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            num_CueID.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            num_CueID.Name = "num_CueID";
            num_CueID.Size = new Size(239, 27);
            num_CueID.TabIndex = 0;
            num_CueID.Value = new decimal(new int[] { 1, 0, 0, int.MinValue });
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_DestCostumeName);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(254, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(245, 81);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Costume Name";
            // 
            // txt_DestCostumeName
            // 
            txt_DestCostumeName.Dock = DockStyle.Fill;
            txt_DestCostumeName.Location = new Point(3, 23);
            txt_DestCostumeName.Name = "txt_DestCostumeName";
            txt_DestCostumeName.Size = new Size(239, 27);
            txt_DestCostumeName.TabIndex = 1;
            // 
            // groupBox_D
            // 
            groupBox_D.Controls.Add(txt_DestName);
            groupBox_D.Dock = DockStyle.Fill;
            groupBox_D.Location = new Point(3, 3);
            groupBox_D.Name = "groupBox_D";
            groupBox_D.Size = new Size(245, 81);
            groupBox_D.TabIndex = 0;
            groupBox_D.TabStop = false;
            groupBox_D.Text = "Destination Name";
            // 
            // txt_DestName
            // 
            txt_DestName.Dock = DockStyle.Fill;
            txt_DestName.Location = new Point(3, 23);
            txt_DestName.Name = "txt_DestName";
            txt_DestName.Size = new Size(239, 27);
            txt_DestName.TabIndex = 1;
            // 
            // groupBox_CostumeBGM
            // 
            groupBox_CostumeBGM.Controls.Add(tlp_CostumeBGM);
            groupBox_CostumeBGM.Dock = DockStyle.Fill;
            groupBox_CostumeBGM.Location = new Point(3, 177);
            groupBox_CostumeBGM.Name = "groupBox_CostumeBGM";
            groupBox_CostumeBGM.Size = new Size(245, 284);
            groupBox_CostumeBGM.TabIndex = 4;
            groupBox_CostumeBGM.TabStop = false;
            groupBox_CostumeBGM.Text = "Costume BGM";
            // 
            // tlp_CostumeBGM
            // 
            tlp_CostumeBGM.ColumnCount = 1;
            tlp_CostumeBGM.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp_CostumeBGM.Controls.Add(chk_DestVictory, 0, 4);
            tlp_CostumeBGM.Controls.Add(chk_DestTalk, 0, 3);
            tlp_CostumeBGM.Controls.Add(chk_DestPinch, 0, 2);
            tlp_CostumeBGM.Controls.Add(chk_DestAmbush, 1, 0);
            tlp_CostumeBGM.Controls.Add(chk_DestNormal, 0, 0);
            tlp_CostumeBGM.Dock = DockStyle.Fill;
            tlp_CostumeBGM.Location = new Point(3, 23);
            tlp_CostumeBGM.Name = "tlp_CostumeBGM";
            tlp_CostumeBGM.RowCount = 5;
            tlp_CostumeBGM.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlp_CostumeBGM.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlp_CostumeBGM.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlp_CostumeBGM.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlp_CostumeBGM.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlp_CostumeBGM.Size = new Size(239, 258);
            tlp_CostumeBGM.TabIndex = 0;
            // 
            // chk_DestVictory
            // 
            chk_DestVictory.AutoSize = true;
            chk_DestVictory.Location = new Point(3, 207);
            chk_DestVictory.Name = "chk_DestVictory";
            chk_DestVictory.Size = new Size(120, 24);
            chk_DestVictory.TabIndex = 4;
            chk_DestVictory.Text = "Battle Results";
            chk_DestVictory.UseVisualStyleBackColor = true;
            // 
            // chk_DestTalk
            // 
            chk_DestTalk.AutoSize = true;
            chk_DestTalk.Location = new Point(3, 156);
            chk_DestTalk.Name = "chk_DestTalk";
            chk_DestTalk.Size = new Size(154, 24);
            chk_DestTalk.TabIndex = 3;
            chk_DestTalk.Text = "Battle Negotiation";
            chk_DestTalk.UseVisualStyleBackColor = true;
            // 
            // chk_DestPinch
            // 
            chk_DestPinch.AutoSize = true;
            chk_DestPinch.Location = new Point(3, 105);
            chk_DestPinch.Name = "chk_DestPinch";
            chk_DestPinch.Size = new Size(194, 24);
            chk_DestPinch.TabIndex = 2;
            chk_DestPinch.Text = "Enemy Advantage Battle";
            chk_DestPinch.UseVisualStyleBackColor = true;
            // 
            // chk_DestAmbush
            // 
            chk_DestAmbush.AutoSize = true;
            chk_DestAmbush.Location = new Point(3, 54);
            chk_DestAmbush.Name = "chk_DestAmbush";
            chk_DestAmbush.Size = new Size(190, 24);
            chk_DestAmbush.TabIndex = 1;
            chk_DestAmbush.Text = "Player Advantage Battle";
            chk_DestAmbush.UseVisualStyleBackColor = true;
            // 
            // chk_DestNormal
            // 
            chk_DestNormal.AutoSize = true;
            chk_DestNormal.Location = new Point(3, 3);
            chk_DestNormal.Name = "chk_DestNormal";
            chk_DestNormal.Size = new Size(124, 24);
            chk_DestNormal.TabIndex = 0;
            chk_DestNormal.Text = "Normal Battle";
            chk_DestNormal.UseVisualStyleBackColor = true;
            // 
            // groupBox_WaveID
            // 
            groupBox_WaveID.Controls.Add(num_WaveID);
            groupBox_WaveID.Dock = DockStyle.Fill;
            groupBox_WaveID.Location = new Point(254, 90);
            groupBox_WaveID.Name = "groupBox_WaveID";
            groupBox_WaveID.Size = new Size(245, 81);
            groupBox_WaveID.TabIndex = 6;
            groupBox_WaveID.TabStop = false;
            groupBox_WaveID.Text = "Wave ID";
            // 
            // num_WaveID
            // 
            num_WaveID.Dock = DockStyle.Fill;
            num_WaveID.Location = new Point(3, 23);
            num_WaveID.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            num_WaveID.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            num_WaveID.Name = "num_WaveID";
            num_WaveID.Size = new Size(239, 27);
            num_WaveID.TabIndex = 0;
            num_WaveID.Value = new decimal(new int[] { 1, 0, 0, int.MinValue });
            // 
            // P5VMusicTool
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 635);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "P5VMusicTool";
            Text = "Persona 5 Vinesauce BGM Tool";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuStrip.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tlp_Collections.ResumeLayout(false);
            groupBox_Songs.ResumeLayout(false);
            groupBox_SelectedCollection.ResumeLayout(false);
            groupBox_SelectedSongProps.ResumeLayout(false);
            tlp_Songs.ResumeLayout(false);
            groupBox_SongDests.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox_SongLocation.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tlp_AssignButtons.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            groupBox_Destinations.ResumeLayout(false);
            groupBox_SelectedDestinationProps.ResumeLayout(false);
            tableLayoutPanel_Dest.ResumeLayout(false);
            groupBox_DestSongs.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)num_CueID).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox_D.ResumeLayout(false);
            groupBox_D.PerformLayout();
            groupBox_CostumeBGM.ResumeLayout(false);
            tlp_CostumeBGM.ResumeLayout(false);
            tlp_CostumeBGM.PerformLayout();
            groupBox_WaveID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)num_WaveID).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem loadProjectToolStripMenuItem;
        private ToolStripMenuItem saveProjectToolStripMenuItem;
        private ToolStripMenuItem generateBGMToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem addCollectionToolStripMenuItem;
        private ToolStripMenuItem removeCollectionToolStripMenuItem;
        private ToolStripMenuItem newProjectToolStripMenuItem;
        private ToolStripMenuItem addDestinationToolStripMenuItem;
        private ToolStripMenuItem removeDestinationToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
        private ToolStripMenuItem addSongToolStripMenuItem;
        private ToolStripMenuItem removeSongToolStripMenuItem;
        private ToolStripMenuItem addDestToCurrentSongToolStripMenuItem;
        private ToolStripMenuItem removeDestFromCurrentSongToolStripMenuItem;
        private ToolStripMenuItem addDestinationToSelectedSongToolStripMenuItem;
        private ToolStripMenuItem moveUpToolStripMenuItem;
        private ToolStripMenuItem moveDownToolStripMenuItem;
        private ToolStripMenuItem addAllDestToDefaultsToolStripMenuItem;
        private TabPage tabPage_Destinations;
        private TabPage tabPage_Songs;
        private SplitContainer splitContainer1;
        private TableLayoutPanel tlp_Collections;
        private GroupBox groupBox_SelectedSongProps;
        private TableLayoutPanel tlp_Songs;
        private GroupBox groupBox_SongDests;
        private ListBox listBox_SongDestinations;
        private GroupBox groupBox1;
        private TextBox txt_SongName;
        private GroupBox groupBox_SongLocation;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btn_SongLocation;
        private TextBox txt_SongPath;
        private ListBox listBox_Songs;
        private ListBox listBox_Collections;
        private SplitContainer splitContainer2;
        private ListBox listBox_Destinations;
        private GroupBox groupBox_SelectedDestinationProps;
        private TableLayoutPanel tableLayoutPanel_Dest;
        private GroupBox groupBox_DestSongs;
        private ListBox listBox_DestinationSongs;
        private GroupBox groupBox3;
        private NumericUpDown num_CueID;
        private GroupBox groupBox2;
        private TextBox txt_DestCostumeName;
        private GroupBox groupBox_D;
        private TextBox txt_DestName;
        private GroupBox groupBox_CostumeBGM;
        private TableLayoutPanel tlp_CostumeBGM;
        private CheckBox chk_DestVictory;
        private CheckBox chk_DestTalk;
        private CheckBox chk_DestPinch;
        private CheckBox chk_DestAmbush;
        private CheckBox chk_DestNormal;
        private GroupBox groupBox_WaveID;
        private NumericUpDown num_WaveID;
        private GroupBox groupBox_SelectedSong;
        private GroupBox groupBox_SelectedCollection;
        private TableLayoutPanel tlp_AssignButtons;
        private Button btn_AssignToSong;
        private Button btn_AssignToDestination;
        private GroupBox groupBox_Songs;
        private GroupBox groupBox_Destinations;
        private Button btn_PlaySong;
        private Button btn_PlayDestSong;
        private ToolStripMenuItem setExtractedBGMPathToolStripMenuItem;
    }
}
