<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim CODCATLabel As System.Windows.Forms.Label
        Dim DESCATLabel As System.Windows.Forms.Label
        Dim SIGCATLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CATEGORIADataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CATEGORIABindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VentasDataSet = New Logical.VentasDataSet()
        Me.CODCATTextBox = New System.Windows.Forms.TextBox()
        Me.DESCATTextBox = New System.Windows.Forms.TextBox()
        Me.SIGCATTextBox = New System.Windows.Forms.TextBox()
        Me.CATEGORIATableAdapter = New Logical.VentasDataSetTableAdapters.CATEGORIATableAdapter()
        Me.TableAdapterManager = New Logical.VentasDataSetTableAdapters.TableAdapterManager()
        Me.CATEGORIABindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.CATEGORIABindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        CODCATLabel = New System.Windows.Forms.Label()
        DESCATLabel = New System.Windows.Forms.Label()
        SIGCATLabel = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CATEGORIADataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CATEGORIABindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CATEGORIABindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CATEGORIABindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'CODCATLabel
        '
        CODCATLabel.AutoSize = True
        CODCATLabel.Location = New System.Drawing.Point(196, 104)
        CODCATLabel.Name = "CODCATLabel"
        CODCATLabel.Size = New System.Drawing.Size(54, 13)
        CODCATLabel.TabIndex = 0
        CODCATLabel.Text = "CODCAT:"
        '
        'DESCATLabel
        '
        DESCATLabel.AutoSize = True
        DESCATLabel.Location = New System.Drawing.Point(362, 104)
        DESCATLabel.Name = "DESCATLabel"
        DESCATLabel.Size = New System.Drawing.Size(53, 13)
        DESCATLabel.TabIndex = 2
        DESCATLabel.Text = "DESCAT:"
        '
        'SIGCATLabel
        '
        SIGCATLabel.AutoSize = True
        SIGCATLabel.Location = New System.Drawing.Point(557, 104)
        SIGCATLabel.Name = "SIGCATLabel"
        SIGCATLabel.Size = New System.Drawing.Size(49, 13)
        SIGCATLabel.TabIndex = 4
        SIGCATLabel.Text = "SIGCAT:"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.CATEGORIADataGridView)
        Me.GroupBox1.Controls.Add(CODCATLabel)
        Me.GroupBox1.Controls.Add(Me.CODCATTextBox)
        Me.GroupBox1.Controls.Add(DESCATLabel)
        Me.GroupBox1.Controls.Add(Me.DESCATTextBox)
        Me.GroupBox1.Controls.Add(SIGCATLabel)
        Me.GroupBox1.Controls.Add(Me.SIGCATTextBox)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(870, 511)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(619, 142)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 11
        Me.Button5.Text = "Eliminar"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(464, 171)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 10
        Me.Button4.Text = "Actualizar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(464, 142)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 9
        Me.Button3.Text = "Modificar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(320, 142)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 8
        Me.Button2.Text = "Guardar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(199, 142)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Nuevo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CATEGORIADataGridView
        '
        Me.CATEGORIADataGridView.AutoGenerateColumns = False
        Me.CATEGORIADataGridView.CausesValidation = False
        Me.CATEGORIADataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.CATEGORIADataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.CATEGORIADataGridView.DataSource = Me.CATEGORIABindingSource
        Me.CATEGORIADataGridView.Location = New System.Drawing.Point(199, 213)
        Me.CATEGORIADataGridView.Name = "CATEGORIADataGridView"
        Me.CATEGORIADataGridView.Size = New System.Drawing.Size(495, 220)
        Me.CATEGORIADataGridView.TabIndex = 6
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "CODCAT"
        Me.DataGridViewTextBoxColumn1.HeaderText = "CATEGORIA"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 150
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "DESCAT"
        Me.DataGridViewTextBoxColumn2.HeaderText = "DESCRIPCION"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 150
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "SIGCAT"
        Me.DataGridViewTextBoxColumn3.HeaderText = "SIGLAS"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 150
        '
        'CATEGORIABindingSource
        '
        Me.CATEGORIABindingSource.DataMember = "CATEGORIA"
        Me.CATEGORIABindingSource.DataSource = Me.VentasDataSet
        '
        'VentasDataSet
        '
        Me.VentasDataSet.DataSetName = "VentasDataSet"
        Me.VentasDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CODCATTextBox
        '
        Me.CODCATTextBox.CausesValidation = False
        Me.CODCATTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CATEGORIABindingSource, "CODCAT", True))
        Me.CODCATTextBox.Enabled = False
        Me.CODCATTextBox.Location = New System.Drawing.Point(256, 101)
        Me.CODCATTextBox.Name = "CODCATTextBox"
        Me.CODCATTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CODCATTextBox.TabIndex = 1
        '
        'DESCATTextBox
        '
        Me.DESCATTextBox.CausesValidation = False
        Me.DESCATTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CATEGORIABindingSource, "DESCAT", True))
        Me.DESCATTextBox.Enabled = False
        Me.DESCATTextBox.Location = New System.Drawing.Point(421, 101)
        Me.DESCATTextBox.Name = "DESCATTextBox"
        Me.DESCATTextBox.Size = New System.Drawing.Size(100, 20)
        Me.DESCATTextBox.TabIndex = 3
        '
        'SIGCATTextBox
        '
        Me.SIGCATTextBox.CausesValidation = False
        Me.SIGCATTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CATEGORIABindingSource, "SIGCAT", True))
        Me.SIGCATTextBox.Enabled = False
        Me.SIGCATTextBox.Location = New System.Drawing.Point(623, 101)
        Me.SIGCATTextBox.Name = "SIGCATTextBox"
        Me.SIGCATTextBox.Size = New System.Drawing.Size(100, 20)
        Me.SIGCATTextBox.TabIndex = 5
        '
        'CATEGORIATableAdapter
        '
        Me.CATEGORIATableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CATEGORIATableAdapter = Me.CATEGORIATableAdapter
        Me.TableAdapterManager.CLIENTETableAdapter = Nothing
        Me.TableAdapterManager.COMPROBANTETableAdapter = Nothing
        Me.TableAdapterManager.DETALLETableAdapter = Nothing
        Me.TableAdapterManager.PRODUCTOTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Logical.VentasDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UsuarioTableAdapter = Nothing
        '
        'CATEGORIABindingNavigator
        '
        Me.CATEGORIABindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.CATEGORIABindingNavigator.BindingSource = Me.CATEGORIABindingSource
        Me.CATEGORIABindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.CATEGORIABindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.CATEGORIABindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.CATEGORIABindingNavigatorSaveItem})
        Me.CATEGORIABindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.CATEGORIABindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.CATEGORIABindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.CATEGORIABindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.CATEGORIABindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.CATEGORIABindingNavigator.Name = "CATEGORIABindingNavigator"
        Me.CATEGORIABindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.CATEGORIABindingNavigator.Size = New System.Drawing.Size(894, 25)
        Me.CATEGORIABindingNavigator.TabIndex = 1
        Me.CATEGORIABindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'CATEGORIABindingNavigatorSaveItem
        '
        Me.CATEGORIABindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.CATEGORIABindingNavigatorSaveItem.Image = CType(resources.GetObject("CATEGORIABindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.CATEGORIABindingNavigatorSaveItem.Name = "CATEGORIABindingNavigatorSaveItem"
        Me.CATEGORIABindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.CATEGORIABindingNavigatorSaveItem.Text = "Save Data"
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(894, 523)
        Me.Controls.Add(Me.CATEGORIABindingNavigator)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form4"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form4"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CATEGORIADataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CATEGORIABindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VentasDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CATEGORIABindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CATEGORIABindingNavigator.ResumeLayout(False)
        Me.CATEGORIABindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents VentasDataSet As VentasDataSet
    Friend WithEvents CATEGORIABindingSource As BindingSource
    Friend WithEvents CATEGORIATableAdapter As VentasDataSetTableAdapters.CATEGORIATableAdapter
    Friend WithEvents TableAdapterManager As VentasDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CATEGORIABindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents CATEGORIABindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents CODCATTextBox As TextBox
    Friend WithEvents DESCATTextBox As TextBox
    Friend WithEvents SIGCATTextBox As TextBox
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents CATEGORIADataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
End Class
