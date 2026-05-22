Public Class Form1

    Dim Precio As String
    Dim Cantidad As String
    Dim IVA As Decimal
    Dim Total As String
    Dim Subtotal As String


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = "0"
        Cantidad = "0"
        Label7.Text = "0"
        Label8.Text = "0"
        Label9.Text = "0"
        MessageBox.Show("Examen realizado por: Alejandro Segura González. Presione ACEPTAR para continuar", "Notificación", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBox2.Text = Cantidad
        If Cantidad > 0 Then
            TextBox2.Text = Cantidad
            Cantidad -= 1
        ElseIf Cantidad <= 0 Then
            MessageBox.Show("No puede haber valores negativos", "Notificación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TextBox2.Text = 0
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox2.Text = Cantidad
        If TextBox2.Text = Cantidad Then
            Cantidad += 1
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Precio = TextBox1.Text
        Cantidad = TextBox2.Text
        Subtotal = Precio * Cantidad
        Label7.Text = Subtotal.ToString
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Subtotal = Label7.Text
        Label8.Text = Subtotal * 0.16
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        IVA = Label8.Text
        Total = Subtotal + IVA
        Label9.Text = Total.ToString
    End Sub
End Class
