Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Dim espresso As Integer = 120
    Dim latte As Integer = 150
    Dim cappuccino As Integer = 160
    Dim americano As Integer = 130
    Dim mocha As Integer = 170

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ComboBox1.Items.Add("Espresso - 120 PHP")
        ComboBox1.Items.Add("Latte - 150 PHP")
        ComboBox1.Items.Add("Cappuccino - 160 PHP")
        ComboBox1.Items.Add("Americano - 130 PHP")
        ComboBox1.Items.Add("Mocha - 170 PHP")
    End Sub

    Private Sub btnPlaceOrder_Click(sender As Object, e As EventArgs) Handles btnPlaceOrder.Click

        If TextBox1.Text = "" Then
            MessageBox.Show("Please enter customer name.")
            Exit Sub
        End If

        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a beverage.")
            Exit Sub
        End If
        Dim qty As Integer = CInt(NumericUpDown1.Value)
        If qty <= 0 Then
            MessageBox.Show("Please enter a valid quantity.")
            Exit Sub
        End If


        Dim price As Integer = 0
        Select Case ComboBox1.SelectedIndex
            Case 0 : price = espresso
            Case 1 : price = latte
            Case 2 : price = cappuccino
            Case 3 : price = americano
            Case 4 : price = mocha
        End Select


        Dim subtotal As Decimal = price * qty
        lblSubTotal.Text = "Subtotal: PHP " & subtotal.ToString("F2")


        Dim discount As Decimal = 0
        If CheckBox1.Checked Then
            discount = subtotal * 0.1D
        End If
        CheckBox1.Text = "Discount: PHP " & discount.ToString("F2")


        Dim finalTotal As Decimal = subtotal - discount
        lblFinal.Text = "Final Total: PHP " & finalTotal.ToString("F2")


        MessageBox.Show("Order for " & TextBox1.Text & " submitted. Total: PHP " & finalTotal.ToString("F2"))
    End Sub
End Class


