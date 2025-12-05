Public Class Form2
    Private Sub CLIENTEBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.CLIENTEBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.VentasDataSet)

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'VentasDataSet.Usuario' table. You can move, or remove it, as needed.
        Me.UsuarioTableAdapter.Fill(Me.VentasDataSet.Usuario)
        'TODO: This line of code loads data into the 'VentasDataSet.CLIENTE' table. You can move, or remove it, as needed.
        Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)

    End Sub

    Private Sub NOMUSULabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        UsuarioDataGridView.Enabled = False
        CODUSUTextBox.Enabled = True
        NOMUSUTextBox.Enabled = True
        CONUSUTextBox.Enabled = True
        DESUSUTextBox.Enabled = True

        CODUSUTextBox.Clear()
        NOMUSUTextBox.Clear()
        CONUSUTextBox.Clear()
        DESUSUTextBox.Clear()
        CODUSUTextBox.Focus()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Len(Trim(CODUSUTextBox.Text)) = 0 Then
            MsgBox("Ingrese codigo", vbCritical, "Validando datos")
            CODUSUTextBox.Focus()
            Exit Sub
        End If

        If Len(Trim(NOMUSUTextBox.Text)) = 0 Then
            MsgBox("Ingrese Apellidos y Nombres", vbCritical, "Validando datos")
            NOMUSUTextBox.Focus()
            Exit Sub
        End If

        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
        UsuarioDataGridView.Enabled = True
        CODUSUTextBox.Enabled = False
        NOMUSUTextBox.Enabled = False
        CONUSUTextBox.Enabled = False
        DESUSUTextBox.Enabled = False

        If MsgBox("Esta seguro de guardar", vbYesNo) = vbYes Then
            Me.UsuarioTableAdapter.Insertar(CODUSUTextBox.Text, NOMUSUTextBox.Text, CONUSUTextBox.Text, DESUSUTextBox.Text)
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
        UsuarioDataGridView.Enabled = False
        CODUSUTextBox.Enabled = False
        NOMUSUTextBox.Enabled = True
        CONUSUTextBox.Enabled = True
        DESUSUTextBox.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If (MsgBox("Estas seguro de modificar los datos?", vbYesNo, "Verfificando Datos")) Then
            Me.UsuarioTableAdapter.Actualizar(CODUSUTextBox.Text, NOMUSUTextBox.Text, CONUSUTextBox.Text, DESUSUTextBox.Text, CODUSUTextBox.Text)
            MsgBox("Datos del cliente actualizado con exito", vbInformation, "Insertar Datos")
            Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)
        End If

        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = False
        Button5.Enabled = True
        UsuarioDataGridView.Enabled = True
        CODUSUTextBox.Enabled = False
        NOMUSUTextBox.Enabled = False
        CONUSUTextBox.Enabled = False
        DESUSUTextBox.Enabled = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("¿Está seguro de eliminar?", vbYesNo) = vbYes Then
            Me.UsuarioTableAdapter.Eliminar(CODUSUTextBox.Text)
            Me.UsuarioTableAdapter.Fill(Me.VentasDataSet.Usuario)

            CODUSUTextBox.Clear()
            NOMUSUTextBox.Clear()
            CONUSUTextBox.Clear()
            DESUSUTextBox.Clear()
        End If
    End Sub
End Class