# README.md
# Robocode Tank Royale - Hybrid Adaptive Rush Greedy Bot

## Deskripsi Singkat

Project ini merupakan implementasi algoritma greedy pada permainan Robocode Tank Royale menggunakan bahasa C# dan .NET 6.0. Bot utama yang dikembangkan menggunakan strategi **Hybrid Adaptive Rush Greedy**, yaitu strategi yang menggabungkan adaptive firepower, evasive movement, rush attack, dan wall avoidance.

Strategi greedy diterapkan dengan memilih aksi terbaik berdasarkan kondisi lokal saat pertandingan berlangsung, seperti:
- jarak musuh
- energi bot
- posisi arena
- kondisi setelah terkena serangan

Bot utama yang digunakan bernama **MANIAa**.

---

## Strategi Bot

### Alternatif 1
Strategi greedy sederhana dengan fokus pada pemilihan power tembakan berdasarkan jarak musuh.

### Alternatif 2
Strategi movement dan dodge untuk meningkatkan survivability bot selama pertandingan.

### Alternatif 3 - Rush-and-Retreat Greedy
Bot melakukan pressure dan rush ketika musuh berada dekat, kemudian melakukan reposition setelah tabrakan.

### Alternatif 4 - Hybrid Adaptive Rush Greedy
Strategi utama yang menggabungkan:
- adaptive firepower
- evasive movement
- rush attack
- wall avoidance
- reposition movement

---

## Requirement

Program membutuhkan:
- .NET SDK 6.0
- Robocode Tank Royale
- Visual Studio Code / IDE C#
- Sistem Operasi Windows

---

## Cara Build dan Menjalankan Program

1. Download atau clone repository.
2. Buka folder project menggunakan Visual Studio Code.
3. Pastikan .NET 6.0 sudah terinstall.
4. Buka terminal pada folder bot.
5. Jalankan command berikut:

```bash
dotnet build

## Kendala Selama Development

Beberapa kendala yang dihadapi selama development:
- Error invalid secret saat koneksi bot ke Robocode Tank Royale.
- Bot tidak terdeteksi akibat konfigurasi file yang belum sinkron.
- Movement bot sempat tidak stabil dan sering berputar di dekat dinding arena.
- Penyesuaian penggunaan method tertentu pada API Robocode Tank Royale.
- Proses tuning movement dan scanning agar bot tetap aktif bergerak.

---

## Author

- Fauzan Habib Pratama - 124140017
- Nafisya Ghalia - 124140100
- Fadilla Andia Putri - 124140136