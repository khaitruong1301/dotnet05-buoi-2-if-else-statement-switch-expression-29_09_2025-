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
xepLoai = dtb switch
{
    < 5 => "Yếu",
    >= 5 and < 6.5 => "Trung bình",
    >= 6.5 and < 8 => "Khá",
    >= 8 and <= 10 => "Giỏi",
    _ => "Không thể xếp loại"
};

//In kết quả ra màn hình
Console.WriteLine($@"
 ---------- Kết quả học lực -----------
    Điểm trung bình: {dtb}
    Xếp loại: {xepLoai}
");




