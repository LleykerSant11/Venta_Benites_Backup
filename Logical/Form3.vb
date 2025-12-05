Public Class Form3
    Private Sub CLIENTEBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.CLIENTEBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.VentasDataSet)

    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'VentasDataSet.CLIENTE' table. You can move, or remove it, as needed.
        Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        CLIENTEDataGridView.Enabled = False
        CODCLITextBox.Enabled = True
        APENOMTextBox.Enabled = True
        DIRCLITextBox.Enabled = True
        TIPDOCComboBox.Enabled = True
        NUMDOCTextBox.Enabled = True

        CODCLITextBox.Clear()
        APENOMTextBox.Clear()
        DIRCLITextBox.Clear()
        TIPDOCComboBox.Text = ""
        NUMDOCTextBox.Clear()
        CODCLITextBox.Focus()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Len(Trim(CODCLITextBox.Text)) = 0 Then
            MsgBox("Ingrese codigo", vbCritical, "Validando datos")
            CODCLITextBox.Focus()
            Exit Sub
        End If

        If Len(Trim(APENOMTextBox.Text)) = 0 Then
            MsgBox("Ingrese Apellidos y Nombres", vbCritical, "Validando datos")
            APENOMTextBox.Focus()
            Exit Sub
        End If

        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
        CLIENTEDataGridView.Enabled = True
        CODCLITextBox.Enabled = False
        APENOMTextBox.Enabled = False
        DIRCLITextBox.Enabled = False
        TIPDOCComboBox.Enabled = False
        NUMDOCTextBox.Enabled = False

        If MsgBox("Esta seguro de guardar", vbYesNo) = vbYes Then
            Me.CLIENTETableAdapter.Insertar(CODCLITextBox.Text, APENOMTextBox.Text, DIRCLITextBox.Text, TIPDOCComboBox.Text, NUMDOCTextBox.Text)
            MsgBox("Datos del cliente registrado con exito", vbInformation, "Insertar Datos")
            Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = True
        Button5.Enabled = False
        CLIENTEDataGridView.Enabled = False
        CODCLITextBox.Enabled = False
        APENOMTextBox.Enabled = True
        DIRCLITextBox.Enabled = True
        TIPDOCComboBox.Enabled = True
        NUMDOCTextBox.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If (MsgBox("Estas seguro de modificar los datos?", vbYesNo, "Verfificando Datos")) Then
            Me.CLIENTETableAdapter.Actualizar(CODCLITextBox.Text, APENOMTextBox.Text, DIRCLITextBox.Text, TIPDOCComboBox.Text, NUMDOCTextBox.Text, CODCLITextBox.Text)
            MsgBox("Datos del cliente actualizado con exito", vbInformation, "Insertar Datos")
            Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)
        End If

        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = False
        Button5.Enabled = True
        CLIENTEDataGridView.Enabled = True
        CODCLITextBox.Enabled = False
        APENOMTextBox.Enabled = False
        DIRCLITextBox.Enabled = False
        TIPDOCComboBox.Enabled = False
        NUMDOCTextBox.Enabled = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("¿Está seguro de eliminar?", vbYesNo) = vbYes Then
            Me.CLIENTETableAdapter.Eliminar(CODCLITextBox.Text)
            Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)

            CODCLITextBox.Clear()
            APENOMTextBox.Clear()
            DIRCLITextBox.Clear()
            TIPDOCComboBox.Text = ""
            NUMDOCTextBox.Clear()
        End If
    End Sub
End Class