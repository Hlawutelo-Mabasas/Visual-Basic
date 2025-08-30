Public Class Form1

    Private Sub EXITToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EXITToolStripMenuItem.Click
        If MessageBox.Show("Do you want to exit?", "~~~~~EXIT~~~~~", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            MessageBox.Show("Goodbye, Appliction is now closing!!!!!", "~~~~~CLOSING~~~~~", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Application.Exit()
        Else
            MessageBox.Show("You may continue with the application", "~~~~~CONTINUING~~~~~", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub DEPARTMENTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DEPARTMENTToolStripMenuItem.Click
        Dim department As New frmDepartment
        department.MdiParent = Me
        department.Show()
    End Sub

    Private Sub STUDENTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles STUDENTToolStripMenuItem.Click
        Dim student As New frmStudent
        student.MdiParent = Me
        student.Show()

    End Sub
End Class
