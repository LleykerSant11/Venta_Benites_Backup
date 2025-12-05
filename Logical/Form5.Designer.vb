<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Dim CODPROLabel As System.Windows.Forms.Label
        Dim DESPROLabel As System.Windows.Forms.Label
        Dim MARPROLabel As System.Windows.Forms.Label
        Dim PREVENLabel As System.Windows.Forms.Label
        Dim CODCATLabel As System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PRODUCTODataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRODUCTOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VentasDataSet = New Logical.VentasDataSet()
        Me.CODPROTextBox = New System.Windows.Forms.TextBox()
        Me.DESPROTextBox = New System.Windows.Forms.TextBox()
        Me.MARPROTextBox = New System.Windows.Forms.TextBox()
        Me.PREVENTextBox = New System.Windows.Forms.TextBox()
        Me.CODCATTextBox = New System.Windows.Forms.TextBox()
        Me.PRODUCTOTableAdapter = New Logical.VentasDataSetTableAdapters.PRODUCTOTableAdapter()
        Me.TableAdapterManager = New Logical.VentasDataSetTableAdapters.TableAdapterManager()
        CODPROLabel = New System.Windows.Forms.Label()
        DESPROLabel = New System.Windows.Forms.Label()
        MARPROLabel = New System.Windows.Forms.Label()
        PREVENLabel = New System.Windows.Forms.Label()
        CODCATLabel = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PRODUCTODataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CODPROLabel
        '
        CODPROLabel.AutoSize = True
        CODPROLabel.Location = New System.Drawing.Point(99, 121)
        CODPROLabel.Name = "CODPROLabel"
        CODPROLabel.Size = New System.Drawing.Size(56, 13)
        CODPROLabel.TabIndex = 0
        CODPROLabel.Text = "CODPRO:"
        '
        'DESPROLabel
        '
        DESPROLabel.AutoSize = True
        DESPROLabel.Location = New System.Drawing.Point(280, 121)
        DESPROLabel.Name = "DESPROLabel"
        DESPROLabel.Size = New System.Drawing.Size(55, 13)
        DESPROLabel.TabIndex = 2
        DESPROLabel.Text = "DESPRO:"
        '
        'MARPROLabel
        '
        MARPROLabel.AutoSize = True
        MARPROLabel.Location = New System.Drawing.Point(99, 153)
        MARPROLabel.Name = "MARPROLabel"
        MARPROLabel.Size = New System.Drawing.Size(57, 13)
        MARPROLabel.TabIndex = 4
        MARPROLabel.Text = "MARPRO:"
        '
        'PREVENLabel
        '
        PREVENLabel.AutoSize = True
        PREVENLabel.Location = New System.Drawing.Point(305, 149)
        PREVENLabel.Name = "PREVENLabel"
        PREVENLabel.Size = New System.Drawing.Size(54, 13)
        PREVENLabel.TabIndex = 6
        PREVENLabel.Text = "PREVEN:"
        '
        'CODCATLabel
        '
        CODCATLabel.AutoSize = True
        CODCATLabel.Location = New System.Drawing.Point(480, 153)
        CODCATLabel.Name = "CODCATLabel"
        CODCATLabel.Size = New System.Drawing.Size(54, 13)
        CODCATLabel.TabIndex = 8
        CODCATLabel.Text = "CODCAT:"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.PRODUCTODataGridView)
        Me.GroupBox1.Controls.Add(CODPROLabel)
        Me.GroupBox1.Controls.Add(Me.CODPROTextBox)
        Me.GroupBox1.Controls.Add(DESPROLabel)
        Me.GroupBox1.Controls.Add(Me.DESPROTextBox)
        Me.GroupBox1.Controls.Add(MARPROLabel)
        Me.GroupBox1.Controls.Add(Me.MARPROTextBox)
        Me.GroupBox1.Controls.Add(PREVENLabel)
        Me.GroupBox1.Controls.Add(Me.PREVENTextBox)
        Me.GroupBox1.Controls.Add(CODCATLabel)
        Me.GroupBox1.Controls.Add(Me.CODCATTextBox)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(826, 589)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(565, 237)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 15
        Me.Button5.Text = "Eliminar"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(411, 266)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 14
        Me.Button4.Text = "Actualizar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(411, 237)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 13
        Me.Button3.Text = "Modoficar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(260, 237)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 12
        Me.Button2.Text = "Guardar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(102, 237)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "Nuevo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'PRODUCTODataGridView
        '
        Me.PRODUCTODataGridView.AutoGenerateColumns = False
        Me.PRODUCTODataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PRODUCTODataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5})
        Me.PRODUCTODataGridView.DataSource = Me.PRODUCTOBindingSource
        Me.PRODUCTODataGridView.Location = New System.Drawing.Point(102, 312)
        Me.PRODUCTODataGridView.Name = "PRODUCTODataGridView"
        Me.PRODUCTODataGridView.Size = New System.Drawing.Size(538, 220)
        Me.PRODUCTODataGridView.TabIndex = 10
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "CODPRO"
        Me.DataGridViewTextBoxColumn1.HeaderText = "CODPRO"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "DESPRO"
        Me.DataGridViewTextBoxColumn2.HeaderText = "DESPRO"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "MARPRO"
        Me.DataGridViewTextBoxColumn3.HeaderText = "MARPRO"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "PREVEN"
        Me.DataGridViewTextBoxColumn4.HeaderText = "PREVEN"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "CODCAT"
        Me.DataGridViewTextBoxColumn5.HeaderText = "CODCAT"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'PRODUCTOBindingSource
        '
        Me.PRODUCTOBindingSource.DataMember = "PRODUCTO"
        Me.PRODUCTOBindingSource.DataSource = Me.VentasDataSet
        '
        'VentasDataSet
        '
        Me.VentasDataSet.DataSetName = "VentasDataSet"
        Me.VentasDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CODPROTextBox
        '
        Me.CODPROTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PRODUCTOBindingSource, "CODPRO", True))
        Me.CODPROTextBox.Enabled = False
        Me.CODPROTextBox.Location = New System.Drawing.Point(161, 114)
        Me.CODPROTextBox.Name = "CODPROTextBox"
        Me.CODPROTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CODPROTextBox.TabIndex = 1
        '
        'DESPROTextBox
        '
        Me.DESPROTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PRODUCTOBindingSource, "DESPRO", True))
        Me.DESPROTextBox.Enabled = False
        Me.DESPROTextBox.Location = New System.Drawing.Point(341, 114)
        Me.DESPROTextBox.Name = "DESPROTextBox"
        Me.DESPROTextBox.Size = New System.Drawing.Size(299, 20)
        Me.DESPROTextBox.TabIndex = 3
        '
        'MARPROTextBox
        '
        Me.MARPROTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PRODUCTOBindingSource, "MARPRO", True))
        Me.MARPROTextBox.Enabled = False
        Me.MARPROTextBox.Location = New System.Drawing.Point(162, 146)
        Me.MARPROTextBox.Name = "MARPROTextBox"
        Me.MARPROTextBox.Size = New System.Drawing.Size(137, 20)
        Me.MARPROTextBox.TabIndex = 5
        '
        'PREVENTextBox
        '
        Me.PREVENTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PRODUCTOBindingSource, "PREVEN", True))
        Me.PREVENTextBox.Enabled = False
        Me.PREVENTextBox.Location = New System.Drawing.Point(365, 149)
        Me.PREVENTextBox.Name = "PREVENTextBox"
        Me.PREVENTextBox.Size = New System.Drawing.Size(100, 20)
        Me.PREVENTextBox.TabIndex = 7
        '
        'CODCATTextBox
        '
        Me.CODCATTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PRODUCTOBindingSource, "CODCAT", True))
        Me.CODCATTextBox.Enabled = False
        Me.CODCATTextBox.Location = New System.Drawing.Point(540, 149)
        Me.CODCATTextBox.Name = "CODCATTextBox"
        Me.CODCATTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CODCATTextBox.TabIndex = 9
        '
        'PRODUCTOTableAdapter
        '
        Me.PRODUCTOTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CATEGORIATableAdapter = Nothing
        Me.TableAdapterManager.CLIENTETableAdapter = Nothing
        Me.TableAdapterManager.COMPROBANTETableAdapter = Nothing
        Me.TableAdapterManager.DETALLETableAdapter = Nothing
        Me.TableAdapterManager.PRODUCTOTableAdapter = Me.PRODUCTOTableAdapter
        Me.TableAdapterManager.TEMPORALTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Logical.VentasDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UsuarioTableAdapter = Nothing
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(850, 601)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form5"
        Me.Text = "Form5"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PRODUCTODataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents VentasDataSet As VentasDataSet
    Friend WithEvents PRODUCTOBindingSource As BindingSource
    Friend WithEvents PRODUCTOTableAdapter As VentasDataSetTableAdapters.PRODUCTOTableAdapter
    Friend WithEvents TableAdapterManager As VentasDataSetTableAdapters.TableAdapterManager
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents PRODUCTODataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents CODPROTextBox As TextBox
    Friend WithEvents DESPROTextBox As TextBox
    Friend WithEvents MARPROTextBox As TextBox
    Friend WithEvents PREVENTextBox As TextBox
    Friend WithEvents CODCATTextBox As TextBox
End Class
