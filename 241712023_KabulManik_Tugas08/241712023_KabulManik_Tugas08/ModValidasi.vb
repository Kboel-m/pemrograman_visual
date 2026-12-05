' Module berisi fungsi pemeriksaan dan pengaman yang dipakai bersama
Module ModValidasi

    ' Mengembalikan True jika semua karakter teks adalah angka 0-9
    Public Function SemuaDigit(teks As String) As Boolean
        If teks.Length = 0 Then Return False
        For Each c As Char In teks
            If c < "0"c OrElse c > "9"c Then Return False
        Next
        Return True
    End Function

    ' Mengembalikan True jika kode berformat BK diikuti 4 digit (huruf kecil diterima)
    Public Function KodeBukuValid(kode As String) As Boolean
        kode = kode.Trim().ToUpper()
        Return kode.Length = 6 AndAlso kode.StartsWith("BK") AndAlso SemuaDigit(kode.Substring(2))
    End Function

    ' Mengamankan kutip dan karakter khusus LIKE agar aman dipakai di ekspresi Filter
    Public Function AmankanFilter(teks As String) As String
        Dim hasil As String = ""
        For Each c As Char In teks
            If c = "'"c Then
                hasil &= "''"
            ElseIf c = "*"c OrElse c = "%"c OrElse c = "["c OrElse c = "]"c Then
                hasil &= "[" & c & "]"
            Else
                hasil &= c
            End If
        Next
        Return hasil
    End Function

End Module