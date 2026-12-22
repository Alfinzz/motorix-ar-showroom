# MOTORIX — AR Car Showroom

Proyek tugas kuliah untuk Android. Buka showroom, pindai marker MOTORIX, lalu putar dan atur ukuran mobil konsep R‑01 di atas marker.

## Environment

| Komponen | Versi atau konfigurasi |
| --- | --- |
| Unity | 6.3 LTS (`6000.3.29f1`) |
| Render pipeline | Universal Render Pipeline 17.3.0, profil Mobile untuk Android |
| UI dan input | uGUI 2.0.0 dan Input System 1.20.1 |
| AR | Vuforia Engine 11.4.4, Image Target **From Image**, lebar fisik 0,16 m |
| Android | API 29+, ARM64, IL2CPP, OpenGLES3, orientasi portrait |
| App ID | `com.motorix.arshowroom` |

Instalasi Editor yang diperiksa memiliki Windows Standalone Support. Modul Android beserta SDK, NDK, dan OpenJDK perlu ditambahkan dari Unity Hub. Project memakai URP untuk profil desktop dan mobile.

## Instalasi dan konfigurasi

1. Buka folder project di Unity Hub dengan Unity 6.3 LTS. Untuk build Android, tambahkan **Android Build Support**, **Android SDK & NDK Tools**, serta **OpenJDK** untuk versi Editor ini.
2. Installer Vuforia 11.4.4 dari materi dosen memuat `com.ptc.vuforia.engine-11.4.4.tgz`. Workspace lokal menyimpan paket itu di `Packages/`. Untuk salinan Git yang baru, letakkan tarball dari materi dosen atau [installer Vuforia](https://developer.vuforia.com/downloads/sdk) di lokasi tersebut agar Unity dapat menyelesaikan dependensi di manifest.
3. Masukkan App License Key Vuforia melalui **Window > Vuforia Configuration** atau pilih komponen Vuforia di AR Camera dan buka konfigurasi dari Inspector. Untuk konfigurasi lokal otomatis, simpan satu baris key di `UserSettings/MotorixVuforiaLicense.txt` sebelum menjalankan generator. File lokal dan aset konfigurasi yang dapat memuat key diabaikan Git.
4. Jalankan **Tools > MOTORIX > Generate Project**. Generator membuat scene yang belum ada, mengatur Image Target, dan memasukkan persis `Main_menu` lalu `AR_camera` ke daftar global **File > Build Profiles**.
5. Untuk build melalui jendela **Build Profiles**, alihkan platform ke **Android** dan gunakan daftar scene global. Untuk build lewat menu MOTORIX, generator menerapkan konfigurasi Android dan memakai kedua scene secara eksplisit.

## Pemakaian dan pengujian

1. Buka `Assets/Scenes/Main_menu.unity` dan tekan **Play**. Coba **How to Use**, **About**, **Start AR**, dan **Menu** pada layar kamera. **Exit** menghentikan Play Mode di Editor dan menutup aplikasi di Android.
2. Jalankan **Tools > MOTORIX > Validate Project** untuk memeriksa daftar scene, event tombol, Canvas, konfigurasi Android, kamera Vuforia, serta tipe dan tekstur Image Target.
3. Cetak [MotorixMarker.png](Assets/Motorix/Art/MotorixMarker.png) selebar **16 cm**. Gunakan gambar utuh dengan skala cetak tetap. Pada perangkat Android, buka **Start AR**, izinkan kamera, dan arahkan ke seluruh gambar dengan pencahayaan merata.
4. Cek bahwa status berubah menjadi **MARKER TERDETEKSI**, mobil muncul di atas marker, dan tombol **Putar 45°**, **− Zoom**, serta **+ Zoom** bekerja. Keluarkan marker dari pandangan untuk mengecek bahwa mobil disembunyikan dan status kembali ke **MENCARI MARKER**.

## Build APK

Jalankan **Tools > MOTORIX > Build Android APK**. Unity menulis hasil ke `Builds/Android/MOTORIX-AR-Showroom.apk` jika build berhasil.

Untuk build dari VS Code di komputer ini, tutup project di Unity Editor dan pilih **Terminal > Run Task > MOTORIX: Build Android APK**. Detail build disimpan di `Logs/motorix-android.log`.

Untuk menjalankan perintah di PowerShell, tutup project ini di Unity sebelum memakai path yang sama.

```powershell
$unityEditor = 'C:\6000.3.29f1\Editor\Unity.exe'
$motorixProject = (Get-Location).Path
& $unityEditor -batchmode -nographics -quit -projectPath $motorixProject -executeMethod Motorix.Editor.ProjectGenerator.GenerateProject -logFile "$motorixProject\Logs\motorix-generate.log"
& $unityEditor -batchmode -nographics -quit -projectPath $motorixProject -executeMethod Motorix.Editor.ProjectValidation.ValidateProject -logFile "$motorixProject\Logs\motorix-validate.log"
& $unityEditor -batchmode -nographics -quit -projectPath $motorixProject -buildTarget Android -executeMethod Motorix.Editor.ProjectGenerator.BuildAndroid -logFile "$motorixProject\Logs\motorix-android.log"
```

## Struktur dan sumber aset

- `Assets/Scenes/` memuat dua scene showroom. Scene template `SampleScene` berada di luar daftar build.
- `Assets/Motorix/Editor/` memuat generator, perakitan UI dan mobil, serta pemeriksaan project.
- `Assets/Motorix/Runtime/` memuat perpindahan scene, safe area, penanganan tracking, dan kontrol mobil.
- `Assets/Motorix/Art/` memuat foto hero dan marker orisinal yang dibuat dengan ImageGen. Barlow dan Barlow Condensed memakai SIL Open Font License. Teks lisensinya disertakan dalam folder font.
- `Assets/Motorix/Generated/` menyimpan prefab, mesh, dan material model orisinal R‑01. Generator dapat membuat aset ini dari sumber C# saat aset belum tersedia.
- `Navigasi.cs` mengadaptasi skrip dosen untuk kedua nama scene dan menambahkan fade. Paket Vuforia 11.4.4 berasal dari folder materi dosen. [Materi kelas](https://drive.google.com/drive/folders/1ZpM9l6kx0tVpWzMcVtIcQQZ-8FNrJdSa)

## Hasil verifikasi di workspace ini

Unity Editor berhasil memuat Vuforia 11.4.4, mengimpor kedua scene dan prefab, serta mengompilasi assembly Motorix Runtime dan Editor. Pemeriksaan file project memvalidasi daftar scene, referensi kamera dan Image Target, sambungan tombol, serta prefab dan mesh R‑01. Percobaan batch mode awal berhenti dengan kode 199 saat menghubungi Unity Licensing Client. Sesudahnya, log Editor interaktif menunjukkan lisensi Unity berhasil terbaca. Play Mode, tracking dengan kamera, dan build APK masih perlu diuji. Build APK memerlukan modul Android.

<details>
<summary>Prompt visual ImageGen bawaan</summary>

**ShowroomHero.png**

> Product-mockup photograph for the hero of a premium automotive mobile app, landscape 3:2. An original, unbranded deep racing teal metallic mid-engine sports coupe, black multi-spoke wheels and razor slim white running lights, photographed very low from the front three-quarter angle with the nose pointing toward the lower right. Full car visible, occupies about 87% of width and centered near 59% of frame height, open negative space above. Almost-black architectural showroom, deep blue-green reflections on charcoal concrete, one broad, very soft overhead light, subtle atmospheric haze. Cinematic premium automotive campaign, refined technical details, dramatic contrast while the silhouette and body are clear. Image only, no words, no graphic elements, no interface, no recognizable badges or logos.

**MotorixMarker.png**

> Square 1:1 print-ready graphic for an automotive augmented-reality image recognition marker. Crisp black and white technical illustration, warm white background, top-down exploded diagram of an original racing engine with intricate mechanically plausible lines, dark dark shapes and high-contrast geometric components. Asymmetric layout with the engine running diagonally from lower left to upper right, intricate high-contrast corner detail in every quadrant, unique dark shapes in each quadrant, a few bright mid-teal accents for a premium automotive technical drawing. Fill 92% of the image, very narrow light breathing room, keep the key details readable in a 16 cm print. Flat, edge-to-edge, precise, no photo mockup, no border, no letters, no numerals, no text, no QR codes, no repeating grids, no drop shadows. The output is the graphic itself.

</details>
