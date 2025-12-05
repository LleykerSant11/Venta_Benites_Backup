<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim NUMCOMLabel As System.Windows.Forms.Label
        Dim NUMSERLabel As System.Windows.Forms.Label
        Dim TOTCOMLabel As System.Windows.Forms.Label
        Dim SUBTOTLabel As System.Windows.Forms.Label
        Dim IGVCOMLabel As System.Windows.Forms.Label
        Dim CODCLILabel As System.Windows.Forms.Label
        Dim FECCOMLabel As System.Windows.Forms.Label
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_buscarP = New System.Windows.Forms.TextBox()
        Me.VentasDataSet = New Logical.VentasDataSet()
        Me.CLIENTEBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CLIENTETableAdapter = New Logical.VentasDataSetTableAdapters.CLIENTETableAdapter()
        Me.TableAdapterManager = New Logical.VentasDataSetTableAdapters.TableAdapterManager()
        Me.PRODUCTOTableAdapter = New Logical.VentasDataSetTableAdapters.PRODUCTOTableAdapter()
        Me.TEMPORALTableAdapter = New Logical.VentasDataSetTableAdapters.TEMPORALTableAdapter()
        Me.CLIENTEDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRODUCTOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCTODataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TEMPORALBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TEMPORALDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.COMPROBANTEBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.COMPROBANTETableAdapter = New Logical.VentasDataSetTableAdapters.COMPROBANTETableAdapter()
        Me.NUMCOMTextBox = New System.Windows.Forms.TextBox()
        Me.NUMSERTextBox = New System.Windows.Forms.TextBox()
        Me.TOTCOMTextBox = New System.Windows.Forms.TextBox()
        Me.SUBTOTTextBox = New System.Windows.Forms.TextBox()
        Me.IGVCOMTextBox = New System.Windows.Forms.TextBox()
        Me.CODCLITextBox = New System.Windows.Forms.TextBox()
        Me.txt_buscarC = New System.Windows.Forms.TextBox()
        Me.FECCOMTextBox = New System.Windows.Forms.TextBox()
        NUMCOMLabel = New System.Windows.Forms.Label()
        NUMSERLabel = New System.Windows.Forms.Label()
        TOTCOMLabel = New System.Windows.Forms.Label()
        SUBTOTLabel = New System.Windows.Forms.Label()
        IGVCOMLabel = New System.Windows.Forms.Label()
        CODCLILabel = New System.Windows.Forms.Label()
        FECCOMLabel = New System.Windows.Forms.Label()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CLIENTEDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTODataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TEMPORALBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TEMPORALDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.COMPROBANTEBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft YaHei", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(43, 63)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(145, 26)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Buscar cliente"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft YaHei", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(43, 180)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(169, 26)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Buscar producto"
        '
        'txt_buscarP
        '
        Me.txt_buscarP.Location = New System.Drawing.Point(221, 179)
        Me.txt_buscarP.Name = "txt_buscarP"
        Me.txt_buscarP.Size = New System.Drawing.Size(183, 20)
        Me.txt_buscarP.TabIndex = 8
        '
        'VentasDataSet
        '
        Me.VentasDataSet.DataSetName = "VentasDataSet"
        Me.VentasDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CLIENTEBindingSource
        '
        Me.CLIENTEBindingSource.DataMember = "CLIENTE"
        Me.CLIENTEBindingSource.DataSource = Me.VentasDataSet
        '
        'CLIENTETableAdapter
        '
        Me.CLIENTETableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CATEGORIATableAdapter = Nothing
        Me.TableAdapterManager.CLIENTETableAdapter = Me.CLIENTETableAdapter
        Me.TableAdapterManager.COMPROBANTETableAdapter = Nothing
        Me.TableAdapterManager.DETALLETableAdapter = Nothing
        Me.TableAdapterManager.PRODUCTOTableAdapter = Me.PRODUCTOTableAdapter
        Me.TableAdapterManager.TEMPORALTableAdapter = Me.TEMPORALTableAdapter
        Me.TableAdapterManager.UpdateOrder = Logical.VentasDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UsuarioTableAdapter = Nothing
        '
        'PRODUCTOTableAdapter
        '
        Me.PRODUCTOTableAdapter.ClearBeforeFill = True
        '
        'TEMPORALTableAdapter
        '
        Me.TEMPORALTableAdapter.ClearBeforeFill = True
        '
        'CLIENTEDataGridView
        '
        Me.CLIENTEDataGridView.AutoGenerateColumns = False
        Me.CLIENTEDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.CLIENTEDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5})
        Me.CLIENTEDataGridView.DataSource = Me.CLIENTEBindingSource
        Me.CLIENTEDataGridView.Location = New System.Drawing.Point(46, 95)
        Me.CLIENTEDataGridView.Name = "CLIENTEDataGridView"
        Me.CLIENTEDataGridView.Size = New System.Drawing.Size(790, 73)
        Me.CLIENTEDataGridView.TabIndex = 10
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "CODCLI"
        Me.DataGridViewTextBoxColumn1.HeaderText = "CODCLI"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "APENOM"
        Me.DataGridViewTextBoxColumn2.HeaderText = "APENOM"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "DIRCLI"
        Me.DataGridViewTextBoxColumn3.HeaderText = "DIRCLI"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "TIPDOC"
        Me.DataGridViewTextBoxColumn4.HeaderText = "TIPDOC"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "NUMDOC"
        Me.DataGridViewTextBoxColumn5.HeaderText = "NUMDOC"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'PRODUCTOBindingSource
        '
        Me.PRODUCTOBindingSource.DataMember = "PRODUCTO"
        Me.PRODUCTOBindingSource.DataSource = Me.VentasDataSet
        '
        'PRODUCTODataGridView
        '
        Me.PRODUCTODataGridView.AutoGenerateColumns = False
        Me.PRODUCTODataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PRODUCTODataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10})
        Me.PRODUCTODataGridView.DataSource = Me.PRODUCTOBindingSource
        Me.PRODUCTODataGridView.Location = New System.Drawing.Point(46, 209)
        Me.PRODUCTODataGridView.Name = "PRODUCTODataGridView"
        Me.PRODUCTODataGridView.Size = New System.Drawing.Size(545, 120)
        Me.PRODUCTODataGridView.TabIndex = 11
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "CODPRO"
        Me.DataGridViewTextBoxColumn6.HeaderText = "CODPRO"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "DESPRO"
        Me.DataGridViewTextBoxColumn7.HeaderText = "DESPRO"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "MARPRO"
        Me.DataGridViewTextBoxColumn8.HeaderText = "MARPRO"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "PREVEN"
        Me.DataGridViewTextBoxColumn9.HeaderText = "PREVEN"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "CODCAT"
        Me.DataGridViewTextBoxColumn10.HeaderText = "CODCAT"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'TEMPORALBindingSource
        '
        Me.TEMPORALBindingSource.DataMember = "TEMPORAL"
        Me.TEMPORALBindingSource.DataSource = Me.VentasDataSet
        '
        'TEMPORALDataGridView
        '
        Me.TEMPORALDataGridView.AutoGenerateColumns = False
        Me.TEMPORALDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TEMPORALDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15})
        Me.TEMPORALDataGridView.DataSource = Me.TEMPORALBindingSource
        Me.TEMPORALDataGridView.Location = New System.Drawing.Point(46, 340)
        Me.TEMPORALDataGridView.Name = "TEMPORALDataGridView"
        Me.TEMPORALDataGridView.Size = New System.Drawing.Size(790, 220)
        Me.TEMPORALDataGridView.TabIndex = 12
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "CODPRO"
        Me.DataGridViewTextBoxColumn11.HeaderText = "CODPRO"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "DESPRO"
        Me.DataGridViewTextBoxColumn12.HeaderText = "DESPRO"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "PREVEN"
        Me.DataGridViewTextBoxColumn13.HeaderText = "PREVEN"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "CANVEN"
        Me.DataGridViewTextBoxColumn14.HeaderText = "CANVEN"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "IMPVEN"
        Me.DataGridViewTextBoxColumn15.HeaderText = "IMPVEN"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(655, 231)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(100, 20)
        Me.TextBox3.TabIndex = 14
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(597, 234)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(52, 13)
        Me.Label6.TabIndex = 19
        Me.Label6.Text = "Cantidad:"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(788, 209)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 23
        Me.Button1.Text = "Agregar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(788, 252)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 24
        Me.Button2.Text = "Quitar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(221, 629)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 25
        Me.Button3.Text = "Facturar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(329, 629)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 26
        Me.Button4.Text = "Guardar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(436, 629)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 27
        Me.Button5.Text = "Nuevo"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'COMPROBANTEBindingSource
        '
        Me.COMPROBANTEBindingSource.DataMember = "COMPROBANTE"
        Me.COMPROBANTEBindingSource.DataSource = Me.VentasDataSet
        '
        'COMPROBANTETableAdapter
        '
        Me.COMPROBANTETableAdapter.ClearBeforeFill = True
        '
        'NUMCOMLabel
        '
        NUMCOMLabel.AutoSize = True
        NUMCOMLabel.Location = New System.Drawing.Point(45, 35)
        NUMCOMLabel.Name = "NUMCOMLabel"
        NUMCOMLabel.Size = New System.Drawing.Size(59, 13)
        NUMCOMLabel.TabIndex = 27
        NUMCOMLabel.Text = "NUMCOM:"
        '
        'NUMCOMTextBox
        '
        Me.NUMCOMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "NUMCOM", True))
        Me.NUMCOMTextBox.Location = New System.Drawing.Point(110, 32)
        Me.NUMCOMTextBox.Name = "NUMCOMTextBox"
        Me.NUMCOMTextBox.Size = New System.Drawing.Size(200, 20)
        Me.NUMCOMTextBox.TabIndex = 28
        '
        'NUMSERLabel
        '
        NUMSERLabel.AutoSize = True
        NUMSERLabel.Location = New System.Drawing.Point(316, 35)
        NUMSERLabel.Name = "NUMSERLabel"
        NUMSERLabel.Size = New System.Drawing.Size(57, 13)
        NUMSERLabel.TabIndex = 29
        NUMSERLabel.Text = "NUMSER:"
        '
        'NUMSERTextBox
        '
        Me.NUMSERTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "NUMSER", True))
        Me.NUMSERTextBox.Location = New System.Drawing.Point(379, 32)
        Me.NUMSERTextBox.Name = "NUMSERTextBox"
        Me.NUMSERTextBox.Size = New System.Drawing.Size(200, 20)
        Me.NUMSERTextBox.TabIndex = 30
        '
        'TOTCOMLabel
        '
        TOTCOMLabel.AutoSize = True
        TOTCOMLabel.Location = New System.Drawing.Point(644, 613)
        TOTCOMLabel.Name = "TOTCOMLabel"
        TOTCOMLabel.Size = New System.Drawing.Size(56, 13)
        TOTCOMLabel.TabIndex = 33
        TOTCOMLabel.Text = "TOTCOM:"
        '
        'TOTCOMTextBox
        '
        Me.TOTCOMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "TOTCOM", True))
        Me.TOTCOMTextBox.Location = New System.Drawing.Point(709, 610)
        Me.TOTCOMTextBox.Name = "TOTCOMTextBox"
        Me.TOTCOMTextBox.Size = New System.Drawing.Size(200, 20)
        Me.TOTCOMTextBox.TabIndex = 34
        '
        'SUBTOTLabel
        '
        SUBTOTLabel.AutoSize = True
        SUBTOTLabel.Location = New System.Drawing.Point(644, 639)
        SUBTOTLabel.Name = "SUBTOTLabel"
        SUBTOTLabel.Size = New System.Drawing.Size(54, 13)
        SUBTOTLabel.TabIndex = 35
        SUBTOTLabel.Text = "SUBTOT:"
        '
        'SUBTOTTextBox
        '
        Me.SUBTOTTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "SUBTOT", True))
        Me.SUBTOTTextBox.Location = New System.Drawing.Point(709, 636)
        Me.SUBTOTTextBox.Name = "SUBTOTTextBox"
        Me.SUBTOTTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SUBTOTTextBox.TabIndex = 36
        '
        'IGVCOMLabel
        '
        IGVCOMLabel.AutoSize = True
        IGVCOMLabel.Location = New System.Drawing.Point(644, 665)
        IGVCOMLabel.Name = "IGVCOMLabel"
        IGVCOMLabel.Size = New System.Drawing.Size(52, 13)
        IGVCOMLabel.TabIndex = 37
        IGVCOMLabel.Text = "IGVCOM:"
        '
        'IGVCOMTextBox
        '
        Me.IGVCOMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "IGVCOM", True))
        Me.IGVCOMTextBox.Location = New System.Drawing.Point(709, 662)
        Me.IGVCOMTextBox.Name = "IGVCOMTextBox"
        Me.IGVCOMTextBox.Size = New System.Drawing.Size(200, 20)
        Me.IGVCOMTextBox.TabIndex = 38
        '
        'CODCLILabel
        '
        CODCLILabel.AutoSize = True
        CODCLILabel.Location = New System.Drawing.Point(45, 586)
        CODCLILabel.Name = "CODCLILabel"
        CODCLILabel.Size = New System.Drawing.Size(49, 13)
        CODCLILabel.TabIndex = 39
        CODCLILabel.Text = "CODCLI:"
        '
        'CODCLITextBox
        '
        Me.CODCLITextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "CODCLI", True))
        Me.CODCLITextBox.Location = New System.Drawing.Point(96, 583)
        Me.CODCLITextBox.Name = "CODCLITextBox"
        Me.CODCLITextBox.Size = New System.Drawing.Size(158, 20)
        Me.CODCLITextBox.TabIndex = 40
        '
        'txt_buscarC
        '
        Me.txt_buscarC.Location = New System.Drawing.Point(212, 69)
        Me.txt_buscarC.Name = "txt_buscarC"
        Me.txt_buscarC.Size = New System.Drawing.Size(183, 20)
        Me.txt_buscarC.TabIndex = 7
        '
        'FECCOMTextBox
        '
        Me.FECCOMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.COMPROBANTEBindingSource, "FECCOM", True))
        Me.FECCOMTextBox.Location = New System.Drawing.Point(657, 36)
        Me.FECCOMTextBox.Name = "FECCOMTextBox"
        Me.FECCOMTextBox.Size = New System.Drawing.Size(100, 20)
        Me.FECCOMTextBox.TabIndex = 41
        '
        'FECCOMLabel
        '
        FECCOMLabel.AutoSize = True
        FECCOMLabel.Location = New System.Drawing.Point(597, 39)
        FECCOMLabel.Name = "FECCOMLabel"
        FECCOMLabel.Size = New System.Drawing.Size(54, 13)
        FECCOMLabel.TabIndex = 40
        FECCOMLabel.Text = "FECCOM:"
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(929, 702)
        Me.Controls.Add(FECCOMLabel)
        Me.Controls.Add(Me.FECCOMTextBox)
        Me.Controls.Add(NUMCOMLabel)
        Me.Controls.Add(Me.NUMCOMTextBox)
        Me.Controls.Add(NUMSERLabel)
        Me.Controls.Add(Me.NUMSERTextBox)
        Me.Controls.Add(TOTCOMLabel)
        Me.Controls.Add(Me.TOTCOMTextBox)
        Me.Controls.Add(SUBTOTLabel)
        Me.Controls.Add(Me.SUBTOTTextBox)
        Me.Controls.Add(IGVCOMLabel)
        Me.Controls.Add(Me.IGVCOMTextBox)
        Me.Controls.Add(CODCLILabel)
        Me.Controls.Add(Me.CODCLITextBox)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TEMPORALDataGridView)
        Me.Controls.Add(Me.PRODUCTODataGridView)
        Me.Controls.Add(Me.CLIENTEDataGridView)
        Me.Controls.Add(Me.txt_buscarP)
        Me.Controls.Add(Me.txt_buscarC)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.MaximizeBox = False
        Me.Name = "Form6"
        Me.Text = "Form6"
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CLIENTEDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTODataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TEMPORALBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TEMPORALDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.COMPROBANTEBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_buscarP As TextBox
    Friend WithEvents VentasDataSet As VentasDataSet
    Friend WithEvents CLIENTEBindingSource As BindingSource
    Friend WithEvents CLIENTETableAdapter As VentasDataSetTableAdapters.CLIENTETableAdapter
    Friend WithEvents TableAdapterManager As VentasDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CLIENTEDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents PRODUCTOTableAdapter As VentasDataSetTableAdapters.PRODUCTOTableAdapter
    Friend WithEvents PRODUCTOBindingSource As BindingSource
    Friend WithEvents TEMPORALTableAdapter As VentasDataSetTableAdapters.TEMPORALTableAdapter
    Friend WithEvents PRODUCTODataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents TEMPORALBindingSource As BindingSource
    Friend WithEvents TEMPORALDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents COMPROBANTEBindingSource As BindingSource
    Friend WithEvents COMPROBANTETableAdapter As VentasDataSetTableAdapters.COMPROBANTETableAdapter
    Friend WithEvents NUMCOMTextBox As TextBox
    Friend WithEvents NUMSERTextBox As TextBox
    Friend WithEvents TOTCOMTextBox As TextBox
    Friend WithEvents SUBTOTTextBox As TextBox
    Friend WithEvents IGVCOMTextBox As TextBox
    Friend WithEvents CODCLITextBox As TextBox
    Friend WithEvents txt_buscarC As TextBox
    Friend WithEvents FECCOMTextBox As TextBox
End Class
