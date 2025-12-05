<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim CODCLILabel As System.Windows.Forms.Label
        Dim APENOMLabel As System.Windows.Forms.Label
        Dim DIRCLILabel As System.Windows.Forms.Label
        Dim TIPDOCLabel As System.Windows.Forms.Label
        Dim NUMDOCLabel As System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CODCLITextBox = New System.Windows.Forms.TextBox()
        Me.APENOMTextBox = New System.Windows.Forms.TextBox()
        Me.DIRCLITextBox = New System.Windows.Forms.TextBox()
        Me.TIPDOCComboBox = New System.Windows.Forms.ComboBox()
        Me.NUMDOCTextBox = New System.Windows.Forms.TextBox()
        Me.CLIENTEDataGridView = New System.Windows.Forms.DataGridView()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CLIENTEBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VentasDataSet = New Logical.VentasDataSet()
        Me.CLIENTETableAdapter = New Logical.VentasDataSetTableAdapters.CLIENTETableAdapter()
        Me.TableAdapterManager = New Logical.VentasDataSetTableAdapters.TableAdapterManager()
        CODCLILabel = New System.Windows.Forms.Label()
        APENOMLabel = New System.Windows.Forms.Label()
        DIRCLILabel = New System.Windows.Forms.Label()
        TIPDOCLabel = New System.Windows.Forms.Label()
        NUMDOCLabel = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CLIENTEDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.CLIENTEDataGridView)
        Me.GroupBox1.Controls.Add(CODCLILabel)
        Me.GroupBox1.Controls.Add(Me.CODCLITextBox)
        Me.GroupBox1.Controls.Add(APENOMLabel)
        Me.GroupBox1.Controls.Add(Me.APENOMTextBox)
        Me.GroupBox1.Controls.Add(DIRCLILabel)
        Me.GroupBox1.Controls.Add(Me.DIRCLITextBox)
        Me.GroupBox1.Controls.Add(TIPDOCLabel)
        Me.GroupBox1.Controls.Add(Me.TIPDOCComboBox)
        Me.GroupBox1.Controls.Add(NUMDOCLabel)
        Me.GroupBox1.Controls.Add(Me.NUMDOCTextBox)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1060, 544)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'CODCLILabel
        '
        CODCLILabel.AutoSize = True
        CODCLILabel.Location = New System.Drawing.Point(146, 85)
        CODCLILabel.Name = "CODCLILabel"
        CODCLILabel.Size = New System.Drawing.Size(49, 13)
        CODCLILabel.TabIndex = 0
        CODCLILabel.Text = "CODCLI:"
        '
        'CODCLITextBox
        '
        Me.CODCLITextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CLIENTEBindingSource, "CODCLI", True))
        Me.CODCLITextBox.Enabled = False
        Me.CODCLITextBox.Location = New System.Drawing.Point(201, 82)
        Me.CODCLITextBox.Name = "CODCLITextBox"
        Me.CODCLITextBox.Size = New System.Drawing.Size(121, 20)
        Me.CODCLITextBox.TabIndex = 1
        '
        'APENOMLabel
        '
        APENOMLabel.AutoSize = True
        APENOMLabel.Location = New System.Drawing.Point(332, 85)
        APENOMLabel.Name = "APENOMLabel"
        APENOMLabel.Size = New System.Drawing.Size(56, 13)
        APENOMLabel.TabIndex = 2
        APENOMLabel.Text = "APENOM:"
        '
        'APENOMTextBox
        '
        Me.APENOMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CLIENTEBindingSource, "APENOM", True))
        Me.APENOMTextBox.Enabled = False
        Me.APENOMTextBox.Location = New System.Drawing.Point(394, 82)
        Me.APENOMTextBox.Name = "APENOMTextBox"
        Me.APENOMTextBox.Size = New System.Drawing.Size(489, 20)
        Me.APENOMTextBox.TabIndex = 3
        '
        'DIRCLILabel
        '
        DIRCLILabel.AutoSize = True
        DIRCLILabel.Location = New System.Drawing.Point(146, 117)
        DIRCLILabel.Name = "DIRCLILabel"
        DIRCLILabel.Size = New System.Drawing.Size(45, 13)
        DIRCLILabel.TabIndex = 4
        DIRCLILabel.Text = "DIRCLI:"
        '
        'DIRCLITextBox
        '
        Me.DIRCLITextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CLIENTEBindingSource, "DIRCLI", True))
        Me.DIRCLITextBox.Enabled = False
        Me.DIRCLITextBox.Location = New System.Drawing.Point(201, 110)
        Me.DIRCLITextBox.Name = "DIRCLITextBox"
        Me.DIRCLITextBox.Size = New System.Drawing.Size(121, 20)
        Me.DIRCLITextBox.TabIndex = 5
        '
        'TIPDOCLabel
        '
        TIPDOCLabel.AutoSize = True
        TIPDOCLabel.Location = New System.Drawing.Point(338, 117)
        TIPDOCLabel.Name = "TIPDOCLabel"
        TIPDOCLabel.Size = New System.Drawing.Size(50, 13)
        TIPDOCLabel.TabIndex = 6
        TIPDOCLabel.Text = "TIPDOC:"
        '
        'TIPDOCComboBox
        '
        Me.TIPDOCComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CLIENTEBindingSource, "TIPDOC", True))
        Me.TIPDOCComboBox.Enabled = False
        Me.TIPDOCComboBox.FormattingEnabled = True
        Me.TIPDOCComboBox.Items.AddRange(New Object() {"DNI", "PSS"})
        Me.TIPDOCComboBox.Location = New System.Drawing.Point(396, 114)
        Me.TIPDOCComboBox.Name = "TIPDOCComboBox"
        Me.TIPDOCComboBox.Size = New System.Drawing.Size(85, 21)
        Me.TIPDOCComboBox.TabIndex = 7
        '
        'NUMDOCLabel
        '
        NUMDOCLabel.AutoSize = True
        NUMDOCLabel.Location = New System.Drawing.Point(498, 122)
        NUMDOCLabel.Name = "NUMDOCLabel"
        NUMDOCLabel.Size = New System.Drawing.Size(58, 13)
        NUMDOCLabel.TabIndex = 8
        NUMDOCLabel.Text = "NUMDOC:"
        '
        'NUMDOCTextBox
        '
        Me.NUMDOCTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CLIENTEBindingSource, "NUMDOC", True))
        Me.NUMDOCTextBox.Enabled = False
        Me.NUMDOCTextBox.Location = New System.Drawing.Point(562, 117)
        Me.NUMDOCTextBox.Name = "NUMDOCTextBox"
        Me.NUMDOCTextBox.Size = New System.Drawing.Size(321, 20)
        Me.NUMDOCTextBox.TabIndex = 9
        '
        'CLIENTEDataGridView
        '
        Me.CLIENTEDataGridView.AutoGenerateColumns = False
        Me.CLIENTEDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.CLIENTEDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5})
        Me.CLIENTEDataGridView.DataSource = Me.CLIENTEBindingSource
        Me.CLIENTEDataGridView.Location = New System.Drawing.Point(149, 257)
        Me.CLIENTEDataGridView.Name = "CLIENTEDataGridView"
        Me.CLIENTEDataGridView.Size = New System.Drawing.Size(734, 220)
        Me.CLIENTEDataGridView.TabIndex = 10
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(149, 171)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "Nuevo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(341, 171)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 12
        Me.Button2.Text = "Guardar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(562, 171)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 13
        Me.Button3.Text = "Modificar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(562, 212)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 14
        Me.Button4.Text = "Actualizar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Enabled = False
        Me.Button5.Location = New System.Drawing.Point(796, 171)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 15
        Me.Button5.Text = "Eliminar"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "CODCLI"
        Me.DataGridViewTextBoxColumn1.HeaderText = "CODIGO "
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "APENOM"
        Me.DataGridViewTextBoxColumn2.HeaderText = "APELLIDOS Y NOMBRE"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 180
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "DIRCLI"
        Me.DataGridViewTextBoxColumn3.HeaderText = "DIRECCION"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 130
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "TIPDOC"
        Me.DataGridViewTextBoxColumn4.HeaderText = "TIPO DE DOCUMENTO"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 180
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "NUMDOC"
        Me.DataGridViewTextBoxColumn5.HeaderText = "N DE DOCUMENTO"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'CLIENTEBindingSource
        '
        Me.CLIENTEBindingSource.DataMember = "CLIENTE"
        Me.CLIENTEBindingSource.DataSource = Me.VentasDataSet
        '
        'VentasDataSet
        '
        Me.VentasDataSet.DataSetName = "VentasDataSet"
        Me.VentasDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        Me.TableAdapterManager.PRODUCTOTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Logical.VentasDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UsuarioTableAdapter = Nothing
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1084, 561)
        Me.Controls.Add(Me.GroupBox1)
        Me.MaximumSize = New System.Drawing.Size(1100, 600)
        Me.Name = "Form3"
        Me.Text = "Form3"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CLIENTEDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents VentasDataSet As VentasDataSet
    Friend WithEvents CLIENTEBindingSource As BindingSource
    Friend WithEvents CLIENTETableAdapter As VentasDataSetTableAdapters.CLIENTETableAdapter
    Friend WithEvents TableAdapterManager As VentasDataSetTableAdapters.TableAdapterManager
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents CLIENTEDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents CODCLITextBox As TextBox
    Friend WithEvents APENOMTextBox As TextBox
    Friend WithEvents DIRCLITextBox As TextBox
    Friend WithEvents TIPDOCComboBox As ComboBox
    Friend WithEvents NUMDOCTextBox As TextBox
End Class
