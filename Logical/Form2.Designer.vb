<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim CODUSULabel As System.Windows.Forms.Label
        Dim NOMUSULabel As System.Windows.Forms.Label
        Dim CONUSULabel As System.Windows.Forms.Label
        Dim DESUSULabel As System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CODUSUTextBox = New System.Windows.Forms.TextBox()
        Me.NOMUSUTextBox = New System.Windows.Forms.TextBox()
        Me.CONUSUTextBox = New System.Windows.Forms.TextBox()
        Me.DESUSUTextBox = New System.Windows.Forms.TextBox()
        Me.UsuarioDataGridView = New System.Windows.Forms.DataGridView()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.CLIENTEBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VentasDataSet = New Logical.VentasDataSet()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UsuarioBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CLIENTETableAdapter = New Logical.VentasDataSetTableAdapters.CLIENTETableAdapter()
        Me.TableAdapterManager = New Logical.VentasDataSetTableAdapters.TableAdapterManager()
        Me.UsuarioTableAdapter = New Logical.VentasDataSetTableAdapters.UsuarioTableAdapter()
        CODUSULabel = New System.Windows.Forms.Label()
        NOMUSULabel = New System.Windows.Forms.Label()
        CONUSULabel = New System.Windows.Forms.Label()
        DESUSULabel = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.UsuarioDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuarioBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.UsuarioDataGridView)
        Me.GroupBox1.Controls.Add(CODUSULabel)
        Me.GroupBox1.Controls.Add(Me.CODUSUTextBox)
        Me.GroupBox1.Controls.Add(NOMUSULabel)
        Me.GroupBox1.Controls.Add(Me.NOMUSUTextBox)
        Me.GroupBox1.Controls.Add(CONUSULabel)
        Me.GroupBox1.Controls.Add(Me.CONUSUTextBox)
        Me.GroupBox1.Controls.Add(DESUSULabel)
        Me.GroupBox1.Controls.Add(Me.DESUSUTextBox)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 28)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1060, 549)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'CODUSULabel
        '
        CODUSULabel.AutoSize = True
        CODUSULabel.Location = New System.Drawing.Point(148, 111)
        CODUSULabel.Name = "CODUSULabel"
        CODUSULabel.Size = New System.Drawing.Size(56, 13)
        CODUSULabel.TabIndex = 0
        CODUSULabel.Text = "CODUSU:"
        '
        'CODUSUTextBox
        '
        Me.CODUSUTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuarioBindingSource, "CODUSU", True))
        Me.CODUSUTextBox.Enabled = False
        Me.CODUSUTextBox.Location = New System.Drawing.Point(210, 108)
        Me.CODUSUTextBox.Name = "CODUSUTextBox"
        Me.CODUSUTextBox.Size = New System.Drawing.Size(127, 20)
        Me.CODUSUTextBox.TabIndex = 1
        '
        'NOMUSULabel
        '
        NOMUSULabel.AutoSize = True
        NOMUSULabel.Location = New System.Drawing.Point(360, 111)
        NOMUSULabel.Name = "NOMUSULabel"
        NOMUSULabel.Size = New System.Drawing.Size(58, 13)
        NOMUSULabel.TabIndex = 2
        NOMUSULabel.Text = "NOMUSU:"
        AddHandler NOMUSULabel.Click, AddressOf Me.NOMUSULabel_Click
        '
        'NOMUSUTextBox
        '
        Me.NOMUSUTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuarioBindingSource, "NOMUSU", True))
        Me.NOMUSUTextBox.Enabled = False
        Me.NOMUSUTextBox.Location = New System.Drawing.Point(424, 108)
        Me.NOMUSUTextBox.Name = "NOMUSUTextBox"
        Me.NOMUSUTextBox.Size = New System.Drawing.Size(374, 20)
        Me.NOMUSUTextBox.TabIndex = 3
        '
        'CONUSULabel
        '
        CONUSULabel.AutoSize = True
        CONUSULabel.Location = New System.Drawing.Point(148, 143)
        CONUSULabel.Name = "CONUSULabel"
        CONUSULabel.Size = New System.Drawing.Size(56, 13)
        CONUSULabel.TabIndex = 4
        CONUSULabel.Text = "CONUSU:"
        '
        'CONUSUTextBox
        '
        Me.CONUSUTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuarioBindingSource, "CONUSU", True))
        Me.CONUSUTextBox.Enabled = False
        Me.CONUSUTextBox.Location = New System.Drawing.Point(210, 140)
        Me.CONUSUTextBox.Name = "CONUSUTextBox"
        Me.CONUSUTextBox.Size = New System.Drawing.Size(151, 20)
        Me.CONUSUTextBox.TabIndex = 5
        '
        'DESUSULabel
        '
        DESUSULabel.AutoSize = True
        DESUSULabel.Location = New System.Drawing.Point(367, 143)
        DESUSULabel.Name = "DESUSULabel"
        DESUSULabel.Size = New System.Drawing.Size(55, 13)
        DESUSULabel.TabIndex = 6
        DESUSULabel.Text = "DESUSU:"
        '
        'DESUSUTextBox
        '
        Me.DESUSUTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuarioBindingSource, "DESUSU", True))
        Me.DESUSUTextBox.Enabled = False
        Me.DESUSUTextBox.Location = New System.Drawing.Point(424, 143)
        Me.DESUSUTextBox.Name = "DESUSUTextBox"
        Me.DESUSUTextBox.Size = New System.Drawing.Size(374, 20)
        Me.DESUSUTextBox.TabIndex = 7
        '
        'UsuarioDataGridView
        '
        Me.UsuarioDataGridView.AutoGenerateColumns = False
        Me.UsuarioDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.UsuarioDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4})
        Me.UsuarioDataGridView.DataSource = Me.UsuarioBindingSource
        Me.UsuarioDataGridView.Location = New System.Drawing.Point(183, 271)
        Me.UsuarioDataGridView.Name = "UsuarioDataGridView"
        Me.UsuarioDataGridView.Size = New System.Drawing.Size(492, 220)
        Me.UsuarioDataGridView.TabIndex = 8
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(183, 192)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Nuevo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(323, 192)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 10
        Me.Button2.Text = "Guardar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(454, 192)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 11
        Me.Button3.Text = "Modificar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(454, 221)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 12
        Me.Button4.Text = "Actualizar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(600, 192)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 13
        Me.Button5.Text = "Eliminar"
        Me.Button5.UseVisualStyleBackColor = True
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
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "CODUSU"
        Me.DataGridViewTextBoxColumn1.HeaderText = "CODIGO "
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "NOMUSU"
        Me.DataGridViewTextBoxColumn2.HeaderText = "NOMBRE DE USUARIO"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 150
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "CONUSU"
        Me.DataGridViewTextBoxColumn3.HeaderText = "CONTRASEÑA"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "DESUSU"
        Me.DataGridViewTextBoxColumn4.HeaderText = "DESUSU"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'UsuarioBindingSource
        '
        Me.UsuarioBindingSource.DataMember = "Usuario"
        Me.UsuarioBindingSource.DataSource = Me.VentasDataSet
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
        'UsuarioTableAdapter
        '
        Me.UsuarioTableAdapter.ClearBeforeFill = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1084, 561)
        Me.Controls.Add(Me.GroupBox1)
        Me.MaximumSize = New System.Drawing.Size(1100, 600)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.UsuarioDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CLIENTEBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuarioBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents VentasDataSet As VentasDataSet
    Friend WithEvents CLIENTEBindingSource As BindingSource
    Friend WithEvents CLIENTETableAdapter As VentasDataSetTableAdapters.CLIENTETableAdapter
    Friend WithEvents TableAdapterManager As VentasDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UsuarioBindingSource As BindingSource
    Friend WithEvents UsuarioTableAdapter As VentasDataSetTableAdapters.UsuarioTableAdapter
    Friend WithEvents UsuarioDataGridView As DataGridView
    Friend WithEvents CODUSUTextBox As TextBox
    Friend WithEvents NOMUSUTextBox As TextBox
    Friend WithEvents CONUSUTextBox As TextBox
    Friend WithEvents DESUSUTextBox As TextBox
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
End Class
