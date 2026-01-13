### Đây là code lấy tỉ giá usd của ngân hàng vietcombank đưa vào database 

### cách chạy trong powershell:

```bash
# 1. Khai báo các biến thông tin
$TaskName = "VcbUsdRateCollector_Daily"
$FolderPath = "C:\Apps\VcbRateCollector"
$ExePath = "$FolderPath\VcbRateCollector.exe"
$Description = "Job lấy tỷ giá USD từ Vietcombank hàng ngày vào lúc 08:30"

# 2. Cấu hình Action (Hành động: Chạy file .exe)
# Quan trọng: -WorkingDirectory đảm bảo ứng dụng tìm thấy file appsettings.json [cite: 3, 23, 24]
$Action = New-ScheduledTaskAction -Execute $ExePath -WorkingDirectory $FolderPath

# 3. Cấu hình Trigger (Thời điểm: 08:30 hàng ngày)
$Trigger = New-ScheduledTaskTrigger -Daily -At 08:30

# 4. Cấu hình Settings (Bật tính năng Run Missed - StartWhenAvailable)
$Settings = New-ScheduledTaskSettingsSet `
    -StartWhenAvailable `
    -AllowStartIfOnBatteries `
    -DontStopIfGoingOnBatteries `
    -ExecutionTimeLimit (New-TimeSpan -Hours 1) `
    -RestartCount 3 `
    -RestartInterval (New-TimeSpan -Minutes 5)

# 5. Đăng ký Task vào hệ thống với quyền cao nhất (Administrator)
Register-ScheduledTask `
    -TaskName $TaskName `
    -Action $Action `
    -Trigger $Trigger `
    -Settings $Settings `
    -Description $Description `
    -User "SYSTEM" `
    -RunLevel Highest `
    -Force
```

### Có thể tạo task schedular bằng cmd ,nhưng lệnh này trong cmd ko có thêm tùy chọn "Run task as soon as possible after a scheduled start is missed"

``` bash
schtasks /create /tn "VcbUsdRateCollector_Daily" /tr "C:\Apps\VcbRateCollector\VcbUsdRateCollector.exe" /sc daily /st 08:30 /rl highest /f
``` 

### kiểm tra xem tính năng "Run Missed" đã được kích hoạt chưa bằng lệnh:

``` bash
(Get-ScheduledTask -TaskName "VcbUsdRateCollector_Daily").Settings.StartWhenAvailable
```


### Có thể mở rộng thêm nhiều tác vụ khác (lấy giá vàng, gửi báo cáo tổng hợp...) bằng Quartz.NET