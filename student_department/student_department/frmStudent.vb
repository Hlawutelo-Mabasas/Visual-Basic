Public Class frmStudent

    Private Sub StudentBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles StudentBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.StudentBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Student_departmentDataSet)

    End Sub

    Private Sub frmStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Student_departmentDataSet.department' table. You can move, or remove it, as needed.
        Me.DepartmentTableAdapter.Fill(Me.Student_departmentDataSet.department)
        'TODO: This line of code loads data into the 'Student_departmentDataSet.student' table. You can move, or remove it, as needed.
        Me.StudentTableAdapter.Fill(Me.Student_departmentDataSet.student)

    End Sub
End Class