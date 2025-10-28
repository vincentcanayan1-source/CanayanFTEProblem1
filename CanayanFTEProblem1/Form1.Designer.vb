<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.ArtworkTitle = New System.Windows.Forms.TextBox()
        Me.ArtistName = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ArtworkPrice = New System.Windows.Forms.TextBox()
        Me.ArtworkCategory = New System.Windows.Forms.ComboBox()
        Me.AddArtwork = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.artist = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.category = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Clear = New System.Windows.Forms.Button()
        Me.Compute = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ArtworkTitle
        '
        Me.ArtworkTitle.Location = New System.Drawing.Point(89, 61)
        Me.ArtworkTitle.Name = "ArtworkTitle"
        Me.ArtworkTitle.Size = New System.Drawing.Size(100, 20)
        Me.ArtworkTitle.TabIndex = 0
        '
        'ArtistName
        '
        Me.ArtistName.Location = New System.Drawing.Point(89, 87)
        Me.ArtistName.Name = "ArtistName"
        Me.ArtistName.Size = New System.Drawing.Size(100, 20)
        Me.ArtistName.TabIndex = 1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'ArtworkPrice
        '
        Me.ArtworkPrice.Location = New System.Drawing.Point(89, 140)
        Me.ArtworkPrice.Name = "ArtworkPrice"
        Me.ArtworkPrice.Size = New System.Drawing.Size(100, 20)
        Me.ArtworkPrice.TabIndex = 3
        '
        'ArtworkCategory
        '
        Me.ArtworkCategory.FormattingEnabled = True
        Me.ArtworkCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        Me.ArtworkCategory.Location = New System.Drawing.Point(89, 113)
        Me.ArtworkCategory.Name = "ArtworkCategory"
        Me.ArtworkCategory.Size = New System.Drawing.Size(121, 21)
        Me.ArtworkCategory.TabIndex = 4
        '
        'AddArtwork
        '
        Me.AddArtwork.Location = New System.Drawing.Point(89, 166)
        Me.AddArtwork.Name = "AddArtwork"
        Me.AddArtwork.Size = New System.Drawing.Size(84, 39)
        Me.AddArtwork.TabIndex = 5
        Me.AddArtwork.Text = "Add Artwork"
        Me.AddArtwork.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.artist, Me.category, Me.price, Me.Column1})
        Me.DataGridView1.Location = New System.Drawing.Point(325, 61)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(413, 150)
        Me.DataGridView1.TabIndex = 7
        '
        'artist
        '
        Me.artist.HeaderText = "Artwork Title"
        Me.artist.Name = "artist"
        '
        'category
        '
        Me.category.HeaderText = "Artist"
        Me.category.Name = "category"
        '
        'price
        '
        Me.price.HeaderText = "Category"
        Me.price.Name = "price"
        '
        'Column1
        '
        Me.Column1.HeaderText = "Price"
        Me.Column1.Name = "Column1"
        '
        'Clear
        '
        Me.Clear.Location = New System.Drawing.Point(406, 217)
        Me.Clear.Name = "Clear"
        Me.Clear.Size = New System.Drawing.Size(75, 23)
        Me.Clear.TabIndex = 8
        Me.Clear.Text = "Clear"
        Me.Clear.UseVisualStyleBackColor = True
        '
        'Compute
        '
        Me.Compute.Location = New System.Drawing.Point(325, 217)
        Me.Compute.Name = "Compute"
        Me.Compute.Size = New System.Drawing.Size(75, 23)
        Me.Compute.TabIndex = 9
        Me.Compute.Text = "Compute"
        Me.Compute.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Compute)
        Me.Controls.Add(Me.Clear)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.AddArtwork)
        Me.Controls.Add(Me.ArtworkCategory)
        Me.Controls.Add(Me.ArtworkPrice)
        Me.Controls.Add(Me.ArtistName)
        Me.Controls.Add(Me.ArtworkTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ArtworkTitle As TextBox
    Friend WithEvents ArtistName As TextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ArtworkPrice As TextBox
    Friend WithEvents ArtworkCategory As ComboBox
    Friend WithEvents AddArtwork As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents artist As DataGridViewTextBoxColumn
    Friend WithEvents category As DataGridViewTextBoxColumn
    Friend WithEvents price As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Clear As Button
    Friend WithEvents Compute As Button
End Class
