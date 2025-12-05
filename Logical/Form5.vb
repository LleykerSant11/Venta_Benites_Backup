Public Class Form5
    Private Sub PRODUCTOBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.PRODUCTOBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.VentasDataSet)

    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'VentasDataSet.PRODUCTO' table. You can move, or remove it, as needed.
        Me.PRODUCTOTableAdapter.Fill(Me.VentasDataSet.PRODUCTO)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        PRODUCTODataGridView.Enabled = False
        CODPROTextBox.Enabled = True
        DESPROTextBox.Enabled = True
        MARPROTextBox.Enabled = True
        PREVENTextBox.Enabled = True


        CODPROTextBox.Clear()
        DESPROTextBox.Clear()
        PREVENTextBox.Clear()
        MARPROTextBox.Clear()
        CODCATTextBox.Focus()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Len(Trim(CODCATTextBox.Text)) = 0 Then
            MsgBox("Ingrese codigo", vbCritical, "Validando datos")
            CODCATTextBox.Focus()
            Exit Sub
        End If

        If Len(Trim(DESPROTextBox.Text)) = 0 Then
            MsgBox("Ingrese Apellidos y Nombres", vbCritical, "Validando datos")
            DESPROTextBox.Focus()
            Exit Sub
        End If

        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
        PRODUCTODataGridView.Enabled = True
        CODPROTextBox.Enabled = False
        DESPROTextBox.Enabled = False
        MARPROTextBox.Enabled = False
        PREVENTextBox.Enabled = False
        CODCATTextBox.Enabled = False

        If MsgBox("Esta seguro de guardar", vbYesNo) = vbYes Then
            Me.PRODUCTOTableAdapter.Insertar(CODPROTextBox.Text, DESPROTextBox.Text, MARPROTextBox.Text, PREVENTextBox.Text, CODCATTextBox.Text)
            MsgBox("Datos del cliente registrado con exito", vbInformation, "Insertar Datos")
            Me.PRODUCTOTableAdapter.Fill(Me.VentasDataSet.PRODUCTO)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = True
        Button5.Enabled = False
        PRODUCTODataGridView.Enabled = False
        CODPROTextBox.Enabled = False
        DESPROTextBox.Enabled = True
        MARPROTextBox.Enabled = True
        PREVENTextBox.Enabled = True
        CODCATTextBox.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If (MsgBox("Estas seguro de modificar los datos?", vbYesNo, "Verfificando Datos")) Then
            Me.PRODUCTOTableAdapter.Actualizar(CODPROTextBox.Text, DESPROTextBox.Text, MARPROTextBox.Text, PREVENTextBox.Text, CODCATTextBox.Text, CODPROTextBox.Text)
            MsgBox("Datos del cliente actualizado con exito", vbInformation, "Insertar Datos")
            Me.PRODUCTOTableAdapter.Fill(Me.VentasDataSet.PRODUCTO)
        End If

        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = False
        Button5.Enabled = True
        PRODUCTODataGridView.Enabled = True
        CODPROTextBox.Enabled = False
        DESPROTextBox.Enabled = False
        MARPROTextBox.Enabled = False
        PREVENTextBox.Enabled = False
        CODCATTextBox.Enabled = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("¿Está seguro de eliminar?", vbYesNo) = vbYes Then
            Me.PRODUCTOTableAdapter.Eliminar(CODPROTextBox.Text)
            Me.PRODUCTOTableAdapter.Fill(Me.VentasDataSet.PRODUCTO)

            CODPROTextBox.Clear()
            DESPROTextBox.Clear()
            MARPROTextBox.Clear()
            PREVENTextBox.Clear()
            CODCATTextBox.Clear()
        End If
    End Sub
End Class