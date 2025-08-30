Public Class frmDepartment

    Private Sub DepartmentBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles DepartmentBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.DepartmentBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Student_departmentDataSet)

    End Sub

    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Student_departmentDataSet.department' table. You can move, or remove it, as needed.
        Me.DepartmentTableAdapter.Fill(Me.Student_departmentDataSet.department)

    End Sub
End Class