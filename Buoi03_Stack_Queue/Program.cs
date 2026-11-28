using System;
using System.Collections.Generic;
using System.Linq;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;   // để nhập/in được tiếng Việt

Console.WriteLine("=== Bài 1: Kiểm tra ngoặc hợp lệ (Stack) ===");
Bai1();

Console.WriteLine("\n=== Bài 2: Lịch sử duyệt web Back/Forward (Stack) ===");
Bai2();

Console.WriteLine("\n=== Bài 3: Call Stack lời gọi hàm (Stack) ===");
Bai3();

Console.WriteLine("\n=== Bài 4: Hệ thống hàng đợi in (Queue) ===");
Bai4();

Console.WriteLine("\n=== Bài 5: Truyền dữ liệu qua mạng (Queue) ===");
Bai5();

Console.WriteLine("\n=== Bài 6: Hàng đợi khách hàng (Queue) ===");
Bai6();

// ---------------------------------------------------------------------------
// Bài 1: Kiểm tra các cặp ngoặc ( ) [ ] { } trong biểu thức có hợp lệ không
// ---------------------------------------------------------------------------
static void Bai1()
{
    Console.Write("Nhập biểu thức: ");
    string bieuThuc = Console.ReadLine() ?? string.Empty;

    Console.WriteLine(KiemTraNgoacHopLe(bieuThuc)
        ? "Biểu thức có cặp ngoặc hợp lệ."
        : "Biểu thức có cặp ngoặc không hợp lệ.");
}

static bool KiemTraNgoacHopLe(string bieuThuc)
{
    Stack<char> nganXep = new();

    foreach (char kyTu in bieuThuc)
    {
        if (kyTu is '(' or '[' or '{')
        {
            nganXep.Push(kyTu);
        }
        else if (kyTu is ')' or ']' or '}')
        {
            if (nganXep.Count == 0)
            {
                return false;
            }

            char ngoacMo = nganXep.Pop();
            if (!LaCapNgoacDung(ngoacMo, kyTu))
            {
                return false;
            }
        }
    }

    return nganXep.Count == 0;
}

static bool LaCapNgoacDung(char ngoacMo, char ngoacDong) =>
    (ngoacMo, ngoacDong) is ('(', ')') or ('[', ']') or ('{', '}');

// ---------------------------------------------------------------------------
// Bài 2: Lịch sử duyệt web với nút Back / Forward (hai Stack)
// ---------------------------------------------------------------------------
static void Bai2()
{
    Stack<string> backStack = new();
    Stack<string> forwardStack = new();
    string currentPage = "Trang chủ";

    while (true)
    {
        Console.WriteLine($"\nTrang hiện tại: {currentPage}");
        Console.WriteLine("1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát");
        Console.Write("Chọn: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Nhập địa chỉ trang mới: ");
                string? newPage = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newPage))
                {
                    backStack.Push(currentPage);
                    currentPage = newPage;
                    forwardStack.Clear();
                }
                break;
            case "2":
                if (backStack.Count > 0)
                {
                    forwardStack.Push(currentPage);
                    currentPage = backStack.Pop();
                }
                else
                {
                    Console.WriteLine("Không còn trang trước.");
                }
                break;
            case "3":
                if (forwardStack.Count > 0)
                {
                    backStack.Push(currentPage);
                    currentPage = forwardStack.Pop();
                }
                else
                {
                    Console.WriteLine("Không còn trang tiếp theo.");
                }
                break;
            case "4":
                Console.WriteLine("Back: " + FormatHistory(backStack));
                Console.WriteLine("Forward: " + FormatHistory(forwardStack));
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}

static string FormatHistory(Stack<string> history) =>
    history.Count == 0 ? "(trống)" : string.Join(" -> ", history);

// ---------------------------------------------------------------------------
// Bài 3: Mô phỏng Call Stack (lưu tên hàm, tham số, địa chỉ quay về)
// ---------------------------------------------------------------------------
static void Bai3()
{
    Stack<FunctionFrame> callStack = new();

    while (true)
    {
        Console.WriteLine("\n1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát");
        Console.Write("Chọn: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Tên hàm: ");
                string? functionName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(functionName))
                {
                    Console.WriteLine("Tên hàm không được để trống.");
                    break;
                }

                Console.Write("Tham số: ");
                string parameters = Console.ReadLine() ?? string.Empty;
                Console.Write("Địa chỉ quay về: ");
                string returnAddress = Console.ReadLine() ?? string.Empty;
                callStack.Push(new FunctionFrame(functionName, parameters, returnAddress));
                Console.WriteLine($"Đã gọi hàm {functionName}.");
                break;
            case "2":
                if (callStack.Count > 0)
                {
                    FunctionFrame finished = callStack.Pop();
                    Console.WriteLine($"Kết thúc {finished.FunctionName}; quay về {finished.ReturnAddress}.");
                }
                else
                {
                    Console.WriteLine("Call Stack đang rỗng.");
                }
                break;
            case "3":
                if (callStack.Count == 0)
                {
                    Console.WriteLine("Call Stack đang rỗng.");
                    break;
                }

                Console.WriteLine("Call Stack (trên cùng trước):");
                foreach (FunctionFrame frame in callStack)
                {
                    Console.WriteLine($"{frame.FunctionName}({frame.Parameters}) -> {frame.ReturnAddress}");
                }
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}

// ---------------------------------------------------------------------------
// Bài 4: Hệ thống hàng đợi in tài liệu (Queue, vào trước ra trước)
// ---------------------------------------------------------------------------
static void Bai4()
{
    Queue<string> printQueue = new();

    while (true)
    {
        Console.WriteLine("\n1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát");
        Console.Write("Chọn: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Tên tài liệu: ");
                string? document = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(document))
                {
                    printQueue.Enqueue(document);
                    Console.WriteLine("Đã thêm tài liệu vào hàng đợi.");
                }
                else
                {
                    Console.WriteLine("Tên tài liệu không được để trống.");
                }
                break;
            case "2":
                if (printQueue.Count > 0)
                {
                    Console.WriteLine($"Đang in: {printQueue.Dequeue()}");
                }
                else
                {
                    Console.WriteLine("Không có tài liệu chờ in.");
                }
                break;
            case "3":
                Console.WriteLine(printQueue.Count == 0
                    ? "Hàng đợi đang trống."
                    : "Thứ tự in: " + string.Join(" -> ", printQueue.ToArray()));
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}

// ---------------------------------------------------------------------------
// Bài 5: Truyền dữ liệu qua mạng - gói tin xử lý theo thứ tự đến (Queue)
// ---------------------------------------------------------------------------
static void Bai5()
{
    Queue<DataPacket> packetQueue = new();
    int nextPacketId = 1;

    while (true)
    {
        Console.WriteLine("\n1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát");
        Console.Write("Chọn: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Nội dung gói tin: ");
                string? content = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(content))
                {
                    DataPacket packet = new(nextPacketId++, content);
                    packetQueue.Enqueue(packet);
                    Console.WriteLine($"Đã thêm gói #{packet.Id} vào hàng đợi.");
                }
                else
                {
                    Console.WriteLine("Nội dung không được để trống.");
                }
                break;
            case "2":
                if (packetQueue.Count > 0)
                {
                    DataPacket packet = packetQueue.Dequeue();
                    Console.WriteLine($"Đã xử lý gói #{packet.Id}: {packet.Content}");
                }
                else
                {
                    Console.WriteLine("Không có gói tin chờ xử lý.");
                }
                break;
            case "3":
                Console.WriteLine(packetQueue.Count == 0
                    ? "Hàng đợi đang trống."
                    : "Các gói đang chờ: " + string.Join(" -> ", packetQueue.ToArray().Select(packet => $"#{packet.Id}")));
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}

// ---------------------------------------------------------------------------
// Bài 6: Hàng đợi khách hàng tại quầy dịch vụ (Queue, lấy số thứ tự)
// ---------------------------------------------------------------------------
static void Bai6()
{
    Queue<Customer> customerQueue = new();
    int nextTicketNumber = 1;

    while (true)
    {
        Console.WriteLine("\n1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát");
        Console.Write("Chọn: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Tên khách hàng: ");
                string? name = Console.ReadLine();
                Console.Write("Loại dịch vụ: ");
                string? service = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(service))
                {
                    Customer customer = new(nextTicketNumber++, name, service);
                    customerQueue.Enqueue(customer);
                    Console.WriteLine($"Đã lấy số {customer.TicketNumber}.");
                }
                else
                {
                    Console.WriteLine("Tên khách và loại dịch vụ không được để trống.");
                }
                break;
            case "2":
                if (customerQueue.Count > 0)
                {
                    Customer customer = customerQueue.Dequeue();
                    Console.WriteLine($"Đang phục vụ số {customer.TicketNumber}: {customer.Name} ({customer.Service}).");
                }
                else
                {
                    Console.WriteLine("Hiện không có khách đang chờ.");
                }
                break;
            case "3":
                Console.WriteLine(customerQueue.Count == 0
                    ? "Hàng đợi đang trống."
                    : string.Join(Environment.NewLine, customerQueue.ToArray().Select(customer =>
                        $"Số {customer.TicketNumber}: {customer.Name} - {customer.Service}")));
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}

record FunctionFrame(string FunctionName, string Parameters, string ReturnAddress);

record DataPacket(int Id, string Content);

record Customer(int TicketNumber, string Name, string Service);
