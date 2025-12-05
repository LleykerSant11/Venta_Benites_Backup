Public Class Form4
    Private Sub CATEGORIABindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles CATEGORIABindingNavigatorSaveItem.Click
        Me.Validate()
        Me.CATEGORIABindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.VentasDataSet)

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'VentasDataSet.CATEGORIA' table. You can move, or remove it, as needed.
        Me.CATEGORIATableAdapter.Fill(Me.VentasDataSet.CATEGORIA)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        CATEGORIADataGridView.Enabled = False
        CODCATTextBox.Enabled = True
        DESCATTextBox.Enabled = True
        SIGCATTextBox.Enabled = True

        CODCATTextBox.Clear()
        DESCATTextBox.Clear()
        SIGCATTextBox.Clear()
        CODCATTextBox.Focus()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Len(Trim(CODCATTextBox.Text)) = 0 Then
            MsgBox("Ingrese codigo", vbCritical, "Validando datos")
            CODCATTextBox.Focus()
            Exit Sub
        End If

        If Len(Trim(DESCATTextBox.Text)) = 0 Then
            MsgBox("Ingrese Apellidos y Nombres", vbCritical, "Validando datos")
            DESCATTextBox.Focus()
            Exit Sub
        End If

        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
        CATEGORIADataGridView.Enabled = True
        CODCATTextBox.Enabled = False
        DESCATTextBox.Enabled = False
        SIGCATTextBox.Enabled = False


        If MsgBox("Esta seguro de guardar", vbYesNo) = vbYes Then
            Me.CATEGORIATableAdapter.Insertar(CODCATTextBox.Text, DESCATTextBox.Text, SIGCATTextBox.Text)
            MsgBox("Datos del cliente registrado con exito", vbInformation, "Insertar Datos")
            Me.CATEGORIATableAdapter.Fill(Me.VentasDataSet.CATEGORIA)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = True
        Button5.Enabled = False
        CATEGORIADataGridView.Enabled = False
        CODCATTextBox.Enabled = False
        DESCATTextBox.Enabled = True
        SIGCATTextBox.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If (MsgBox("Estas seguro de modificar los datos?", vbYesNo, "Verfificando Datos")) Then
            Me.CATEGORIATableAdapter.Actualizar(CODCATTextBox.Text, DESCATTextBox.Text, SIGCATTextBox.Text, CODCATTextBox.Text)
            MsgBox("Datos del cliente actualizado con exito", vbInformation, "Insertar Datos")
            Me.CATEGORIATableAdapter.Fill(Me.VentasDataSet.CATEGORIA)
        End If

        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = False
        Button5.Enabled = True
        CATEGORIADataGridView.Enabled = True
        CODCATTextBox.Enabled = False
        DESCATTextBox.Enabled = False
        SIGCATTextBox.Enabled = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        Me.CATEGORIATableAdapter.Eliminar(CODCATTextBox.Text)
            Me.CATEGORIATableAdapter.Fill(Me.VentasDataSet.CATEGORIA)

            CODCATTextBox.Clear()
            DESCATTextBox.Clear()
            SIGCATTextBox.Clear()

    End Sub
End Class