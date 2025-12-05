Imports System.Data.SqlClient
Public Class Form6
    Private dwp As DataView
    Private dw As DataView
    Private Sub CLIENTEBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.CLIENTEBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.VentasDataSet)

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'VentasDataSet.COMPROBANTE' table. You can move, or remove it, as needed.
        Me.COMPROBANTETableAdapter.Fill(Me.VentasDataSet.COMPROBANTE)
        'TODO: This line of code loads data into the 'VentasDataSet.TEMPORAL' table. You can move, or remove it, as needed.
        Me.TEMPORALTableAdapter.Fill(Me.VentasDataSet.TEMPORAL)
        'TODO: This line of code loads data into the 'VentasDataSet.PRODUCTO' table. You can move, or remove it, as needed.
        Me.PRODUCTOTableAdapter.Fill(Me.VentasDataSet.PRODUCTO)
        dwp = Me.VentasDataSet.CLIENTE.DefaultView
        PRODUCTODataGridView.DataSource = dwp
        'TODO: This line of code loads data into the 'VentasDataSet.CLIENTE' table. You can move, or remove it, as needed.
        Me.CLIENTETableAdapter.Fill(Me.VentasDataSet.CLIENTE)
        dw = Me.VentasDataSet.CLIENTE.DefaultView
        CLIENTEDataGridView.DataSource = dw

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles txt_buscarC.TextChanged
        dw.RowFilter = String.Format("APENOM LIKE '%{0}%'", txt_buscarC.Text)
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txt_buscarP.TextChanged
        dwp.RowFilter = String.Format("APENOM LIKE '%{0}%'", txt_buscarP.Text)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class