/* Viết chương trình cho phép người dùng nhập vào điểm toán, lý, hoá. Yêu cầu tính điểm trung bình và xếp loại theo rank hạng như sau
    Điểm trung bình >= 8.0: Xếp loại Giỏi
    Điểm trung bình >= 6.5 và < 8.0: Xếp loại Khá
    Điểm trung bình >= 5.0 và < 6.5: Xếp loại Trung bình
    Điểm trung bình < 5.0: Xếp loại Yếu
*/
//input: toan :double, ly: double, hoa:double
Console.WriteLine($@"Nhập vào điểm toán: ");
double toan = Convert.ToDouble(Console.ReadLine());
Console.WriteLine($@"Nhập vào điểm lý: ");
double ly = Convert.ToDouble(Console.ReadLine());
Console.WriteLine($@"Nhập vào điểm hoá:");
double hoa = Convert.ToDouble(Console.ReadLine());
//output: diemTrungBinh: double, xepLoai: string
double dtb = 0;
string xepLoai = "";
//process:
dtb = (toan + ly + hoa) / 3; //output 1
//Xếp loại dựa vào if else kết hợp logical operator
if (dtb < 5)
{
    xepLoai = "Yếu";
}
else if (dtb >= 5 && dtb < 6.5)
{
    xepLoai = "Trung bình";
}
else if (dtb >= 6.5 && dtb < 8)
{
    xepLoai = "Khá";
}
else if (dtb >= 8 && dtb <= 10)
{
    xepLoai = "Giỏi";
}
else
{
    xepLoai = "Không thể xếp loại";
}
//In kết quả ra màn hình
Console.WriteLine($@"
 ---------- Kết quả học lực -----------
    Điểm trung bình: {dtb}
    Xếp loại: {xepLoai}
");




