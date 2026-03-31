using System;
using System.Collections.Generic; // Dibutuhkan untuk menggunakan List

namespace modul5_NIM 
{
    // Ini Class dari tugas sebelumnya (Bagian 4)
    public class Penjumlahan {
        public void JumlahTigaAngka<T>(T angka1, T angka2, T angka3) {
            dynamic a = angka1, b = angka2, c = angka3;
            Console.WriteLine(a + b + c);
        }
    }

    // --- MULAI BAGIAN 6 ---
    // Class Generic dengan parameter T [cite: 97]
    public class SimpleDataBase<T> {
        // Variabel untuk menyimpan list data dan list tanggal [cite: 109, 112, 113]
        private List<T> storedData;
        private List<DateTime> inputDates;

        // Konstruktor: Menyiapkan list kosong saat class dibuat [cite: 118]
        public SimpleDataBase() {
            this.storedData = new List<T>();
            this.inputDates = new List<DateTime>();
        }

        // Method untuk menambah data baru [cite: 119]
        public void AddNewData(T data) {
            storedData.Add(data);
            inputDates.Add(DateTime.Now); // Mencatat waktu saat ini
        }

        // Method untuk menampilkan semua data ke layar [cite: 120]
        public void PrintAllData() {
            for (int i = 0; i < storedData.Count; i++) {
                // Mencetak sesuai format yang diminta jurnal 
                Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
            }
        }
    }

    class Program {
        static void Main(string[] args) {
            // Memanggil Bagian 4 (Generic Method)
            Penjumlahan p = new Penjumlahan();
            Console.WriteLine("Hasil Penjumlahan:");
            p.JumlahTigaAngka<long>(12L, 34L, 56L); // Gunakan 2 digit NIM Anda [cite: 73]

            Console.WriteLine("\nIsi Database:");
            // Memanggil Bagian 6 (Generic Class) [cite: 122]
            SimpleDataBase<long> db = new SimpleDataBase<long>();
            db.AddNewData(12L); // Data 1
            db.AddNewData(34L); // Data 2
            db.AddNewData(56L); // Data 3
            db.PrintAllData();
        }
    }
}