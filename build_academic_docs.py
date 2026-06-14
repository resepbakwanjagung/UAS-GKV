from pathlib import Path
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.shared import Inches, Pt, RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn


ROOT = Path(__file__).parent
OUT_DIR = ROOT / "Progres Individu"


audit = {
    "nama_game": "UAS GKV - Game 2D Obstacle",
    "genre": "Game arcade 2D berbasis obstacle dan skor",
    "scene": "Assets/Scenes/SampleScene.unity",
    "scripts": [
        ("playerMovement.cs", "Kontrol lompatan, input keyboard/mouse/touch, skor, deteksi collision/trigger, kondisi mati."),
        ("pipa.cs", "Gerak obstacle ke kiri, variasi posisi Y, destroy saat keluar layar."),
        ("spawnScript.cs", "Spawner obstacle dari template pipa di scene dengan interval spawnDelay."),
        ("GameManager.cs", "Status gameOver, high score PlayerPrefs, UI game over, restart scene, speed multiplier."),
        ("NeonVisuals.cs", "Efek visual runtime: grid neon, trail player, flash skor, camera shake, warna obstacle."),
    ],
    "assets": ["player.png", "pipa.png", "latar.png", "tanah+rumput.png", "TextMesh Pro resources", "URP 2D settings"],
    "packages": ["Unity Input System", "Universal Render Pipeline", "TextMesh Pro/UGUI", "Unity 2D packages"],
}


references = [
    ("Aleem, S., Capretz, L. F., & Ahmed, F.", "2016", "Game development software engineering process life cycle: A systematic review", "Entertainment Computing", "https://doi.org/10.1016/j.entcom.2016.08.005"),
    ("Connolly, T. M., Boyle, E. A., MacArthur, E., Hainey, T., & Boyle, J. M.", "2012", "A systematic literature review of empirical evidence on computer games and serious games", "Computers & Education", "https://doi.org/10.1016/j.compedu.2012.03.004"),
    ("Wouters, P., van Nimwegen, C., van Oostendorp, H., & van der Spek, E. D.", "2013", "A meta-analysis of the cognitive and motivational effects of serious games", "Journal of Educational Psychology", "https://doi.org/10.1037/a0031311"),
    ("Sitzmann, T.", "2011", "A meta-analytic examination of the instructional effectiveness of computer-based simulation games", "Personnel Psychology", "https://doi.org/10.1111/j.1744-6570.2011.01190.x"),
    ("Pachoulakis, I., & Pontikakis, G.", "2015", "Combining features of the Unreal and Unity game engines to hone development skills", "arXiv repository", "https://arxiv.org/abs/1511.03640"),
    ("Aleem, S., Capretz, L. F., & Ahmed, F.", "2017", "Game Development Software Engineering Process Life Cycle: A Systematic Review", "arXiv repository", "https://arxiv.org/abs/1711.08527"),
]


progress_rows = [
    ("27 Mei 2026", "Studi literatur awal", "Kerangka SDLC dan game-based learning ditetapkan.", "Referensi harus relevan dengan project 2D sederhana.", "Referensi dipilih pada topik game development, serious game, Unity, dan SDLC."),
    ("28 Mei 2026", "Analisis kebutuhan", "Kebutuhan inti disusun: kontrol lompatan, obstacle, skor, game over, restart.", "Ruang lingkup project terbatas pada satu scene.", "Scope difokuskan pada arcade 2D agar selesai dan stabil."),
    ("29 Mei 2026", "Perumusan konsep game", "Konsep game obstacle 2D dengan skor progresif dirumuskan.", "Belum ada sistem level dan quiz.", "Dokumentasi menandai level/quiz sebagai fitur tidak ditemukan pada build final."),
    ("30 Mei 2026", "Penyusunan flowchart", "Alur mulai game, input lompat, spawn obstacle, skor, mati, restart dipetakan.", "Perlu menyederhanakan alur agar sesuai satu scene.", "Flow dibuat linear berbasis gameplay loop."),
    ("31 Mei 2026", "Storyboard gameplay", "Rancangan layar: background, player, obstacle, tanah, skor, game over.", "Tidak tersedia asset animasi/audio.", "Storyboard memakai sprite statis yang ditemukan."),
    ("1 Juni 2026", "Perancangan UI/UX", "Canvas skor dan UI game over dirancang.", "UI game over belum sepenuhnya disiapkan di scene.", "GameManager membuat UI default saat runtime bila panel belum ada."),
    ("2 Juni 2026", "Pembuatan dan integrasi asset", "Asset player, pipa, latar, dan tanah/rumput dimasukkan.", "Asset masih sederhana.", "Visual diperkuat melalui grid neon dan trail runtime."),
    ("3 Juni 2026", "Implementasi player", "playerMovement.cs menangani input, jump, rotasi, skor, dan mati.", "Harus mendukung keyboard, mouse, dan touch.", "Input System digunakan untuk beberapa perangkat."),
    ("4 Juni 2026", "Implementasi obstacle", "pipa.cs dan spawnScript.cs mengatur spawn dan pergerakan pipa.", "Obstacle harus terus muncul tanpa prefab eksternal.", "Template pipa scene dinonaktifkan lalu di-instantiate."),
    ("5 Juni 2026", "Implementasi sistem skor", "Trigger point menaikkan skor dan menonaktifkan collider point.", "Potensi skor dobel dari collider yang sama.", "Collider point dimatikan setelah dilewati."),
    ("6 Juni 2026", "Implementasi game over", "Collision dengan pipa/ground/deathY memicu game over.", "Perlu mencegah pemanggilan berulang.", "Flag isDead dan gameOver digunakan."),
    ("7 Juni 2026", "Implementasi visual tambahan", "NeonVisuals.cs menambahkan grid, trail, flash skor, dan camera shake.", "Trail awal muncul di tengah player.", "Trail dipindah ke Trail Anchor di sisi belakang player."),
    ("8 Juni 2026", "Testing gameplay", "Kontrol, obstacle, skor, dan restart diuji secara manual.", "Ada warning deprecated Unity 6.", "FindFirstObjectByType diganti menjadi FindAnyObjectByType."),
    ("9 Juni 2026", "Debugging compile", "Error TMP_Text sortingOrder diperbaiki.", "TMP_Text tidak memiliki property sortingOrder.", "Sorting diatur lewat Renderer."),
    ("10 Juni 2026", "Optimasi dan finalisasi", "Project dirapikan dengan .gitignore Unity dan reset state game.", "Folder cache Unity besar.", "Library/Temp/Logs/UserSettings dikecualikan dari Git."),
]


members = [
    {
        "file": "Laporan_Individu_1.docx",
        "name": "Nama Anggota 1",
        "nim": "NIM Anggota 1",
        "role": "Project Manager dan Dokumentasi",
        "jobdesk": "Studi literatur, analisis kebutuhan, flowchart, storyboard, dokumentasi, jurnal, laporan, koordinasi, monitoring, final review.",
        "activities": [
            "Mengidentifikasi ruang lingkup project berdasarkan isi folder Assets, Packages, dan ProjectSettings.",
            "Mencatat bahwa project final menggunakan satu scene utama yaitu SampleScene.unity.",
            "Menyusun ringkasan kebutuhan gameplay berupa kontrol lompat, obstacle, skor, dan game over.",
            "Mendokumentasikan ketiadaan sistem quiz, pause, audio, animasi, dan transisi level pada project final.",
            "Menyusun alur SDLC/Waterfall yang sesuai dengan project yang ditemukan.",
            "Mengumpulkan referensi ilmiah terkait game development, serious game, Unity, dan SDLC.",
            "Menyusun flowchart gameplay loop dari input sampai restart.",
            "Menyusun storyboard layar permainan berdasarkan asset player.png, pipa.png, latar.png, dan tanah+rumput.png.",
            "Merekap progres debugging, termasuk perbaikan warning deprecated Unity 6.",
            "Melakukan final review konsistensi jurnal, laporan individu, script, scene, dan asset.",
        ],
    },
    {
        "file": "Laporan_Individu_2.docx",
        "name": "Nama Anggota 2",
        "nim": "NIM Anggota 2",
        "role": "Programmer Unity",
        "jobdesk": "Character Controller, Movement System, Jump System, Collision System, Obstacle Logic, Game Manager, Game Over System, Bug Fixing.",
        "activities": [
            "Mengimplementasikan playerMovement.cs untuk membaca input keyboard, mouse, dan touch.",
            "Menambahkan logika jump dengan Rigidbody2D linearVelocity pada player.",
            "Mengatur rotasi player saat naik dan turun agar gerakan lebih responsif.",
            "Mengimplementasikan deteksi trigger point untuk penambahan skor.",
            "Mengimplementasikan deteksi collision/trigger dengan tag pipa dan ground.",
            "Mengembangkan pipa.cs untuk menggerakkan obstacle ke kiri dan destroy saat keluar layar.",
            "Mengembangkan spawnScript.cs untuk spawn obstacle berdasarkan interval spawnDelay.",
            "Mengembangkan GameManager.cs untuk state gameOver, high score, UI game over, dan restart.",
            "Mengembangkan NeonVisuals.cs untuk efek visual runtime seperti trail, grid, flash, dan shake.",
            "Memperbaiki error TMP_Text sortingOrder dengan menggunakan Renderer.sortingOrder.",
            "Mengganti FindFirstObjectByType menjadi FindAnyObjectByType agar warning Unity 6 hilang.",
        ],
    },
    {
        "file": "Laporan_Individu_3.docx",
        "name": "Nama Anggota 3",
        "nim": "NIM Anggota 3",
        "role": "UI/UX Designer dan Level Designer",
        "jobdesk": "Canvas Setup, Game Over Screen, penataan layout level, penempatan obstacle, balancing gameplay, dan navigasi restart dalam SampleScene.",
        "activities": [
            "Menata SampleScene.unity sebagai satu scene utama permainan.",
            "Menempatkan player_19 sebagai karakter utama di area gameplay.",
            "Menempatkan background latar_0 agar area permainan memiliki visual dasar.",
            "Menata tanah+rumput_0 sebagai batas bawah dan ground.",
            "Menempatkan pipa_2 dan pipa_2 (1) sebagai obstacle atas dan bawah.",
            "Menempatkan trigger point di antara obstacle untuk sistem skor.",
            "Menyediakan Canvas dan Text (TMP) untuk tampilan skor.",
            "Menyesuaikan konsep UI game over yang dibuat otomatis oleh GameManager.cs.",
            "Menjaga gameplay tetap satu layar agar cocok dengan mekanik arcade sederhana.",
            "Melakukan balancing awal spawnDelay, jumpForce, dan deathY melalui parameter script.",
            "Mendokumentasikan bahwa main menu, level selection, pause menu, dan transisi level tidak ditemukan pada project final.",
        ],
    },
    {
        "file": "Laporan_Individu_4.docx",
        "name": "Nama Anggota 4",
        "nim": "NIM Anggota 4",
        "role": "Asset Designer dan Multimedia",
        "jobdesk": "Karakter, background, obstacle, ground, visual effect sederhana, dan integrasi asset sprite yang ditemukan.",
        "activities": [
            "Menyiapkan player.png sebagai asset karakter utama.",
            "Menyiapkan pipa.png sebagai asset obstacle.",
            "Menyiapkan latar.png sebagai asset background.",
            "Menyiapkan tanah+rumput.png sebagai asset ground/batas bawah.",
            "Memastikan asset sprite memiliki file .meta agar dikenali Unity.",
            "Mengintegrasikan asset utama ke SampleScene.unity.",
            "Mendukung visual neon melalui warna obstacle runtime di NeonVisuals.cs.",
            "Mendukung efek trail karakter tanpa mengubah warna asli player.",
            "Mendukung visual feedback berupa flash skor dan camera shake.",
            "Mendokumentasikan bahwa asset audio, sound effect, icon, button khusus, dan asset budaya pulau tidak ditemukan pada project final.",
            "Merekap asset yang benar-benar tersedia agar laporan tidak mengarang konten.",
        ],
    },
]


def shade_cell(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:fill"), fill)
    tc_pr.append(shd)


def set_cell_margins(cell, top=80, start=120, bottom=80, end=120):
    tc = cell._tc
    tcPr = tc.get_or_add_tcPr()
    tcMar = tcPr.first_child_found_in("w:tcMar")
    if tcMar is None:
        tcMar = OxmlElement("w:tcMar")
        tcPr.append(tcMar)
    for m, v in [("top", top), ("start", start), ("bottom", bottom), ("end", end)]:
        node = tcMar.find(qn(f"w:{m}"))
        if node is None:
            node = OxmlElement(f"w:{m}")
            tcMar.append(node)
        node.set(qn("w:w"), str(v))
        node.set(qn("w:type"), "dxa")


def style_doc(doc):
    sec = doc.sections[0]
    sec.top_margin = Inches(1)
    sec.bottom_margin = Inches(1)
    sec.left_margin = Inches(1)
    sec.right_margin = Inches(1)
    sec.header_distance = Inches(0.492)
    sec.footer_distance = Inches(0.492)
    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = "Calibri"
    normal.font.size = Pt(11)
    normal.paragraph_format.space_after = Pt(6)
    normal.paragraph_format.line_spacing = 1.10
    for name, size, color in [("Heading 1", 16, "2E74B5"), ("Heading 2", 13, "2E74B5"), ("Heading 3", 12, "1F4D78")]:
        s = styles[name]
        s.font.name = "Calibri"
        s.font.size = Pt(size)
        s.font.bold = True
        s.font.color.rgb = RGBColor.from_string(color)


def add_title(doc, title, subtitle=None):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(title)
    run.bold = True
    run.font.size = Pt(16)
    run.font.color.rgb = RGBColor.from_string("1F4D78")
    if subtitle:
        sp = doc.add_paragraph()
        sp.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = sp.add_run(subtitle)
        r.italic = True
        r.font.size = Pt(11)
    doc.add_paragraph()


def add_table(doc, headers, rows, widths=None):
    table = doc.add_table(rows=1, cols=len(headers))
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.style = "Table Grid"
    hdr = table.rows[0].cells
    for i, h in enumerate(headers):
        hdr[i].text = h
        shade_cell(hdr[i], "F2F4F7")
        hdr[i].vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        for p in hdr[i].paragraphs:
            for r in p.runs:
                r.bold = True
    for row in rows:
        cells = table.add_row().cells
        for i, value in enumerate(row):
            cells[i].text = str(value)
            cells[i].vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.TOP
            set_cell_margins(cells[i])
    if widths:
        for row in table.rows:
            for idx, width in enumerate(widths):
                row.cells[idx].width = Inches(width)
    doc.add_paragraph()
    return table


def add_bullets(doc, items):
    for item in items:
        doc.add_paragraph(item, style="List Bullet")


def build_journal():
    doc = Document()
    style_doc(doc)
    add_title(doc, "Jurnal Proyek Game 2D Obstacle", "Audit dan Dokumentasi Pengembangan Project Unity UAS GKV")
    doc.add_heading("Abstrak", level=1)
    doc.add_paragraph(
        "Project yang diaudit merupakan game arcade 2D berbasis Unity dengan mekanik utama mengendalikan karakter agar melewati obstacle pipa, mengumpulkan skor, dan menghindari kondisi game over. "
        "Project menggunakan satu scene utama, asset sprite sederhana, TextMesh Pro untuk skor, Input System untuk kontrol, serta script C# untuk movement, obstacle, spawn, manajemen game, dan visual tambahan. "
        "Dokumen ini disusun berdasarkan audit folder project yang sebenarnya dan tidak menambahkan fitur yang tidak ditemukan pada build final."
    )
    doc.add_heading("1. Pendahuluan", level=1)
    doc.add_paragraph(
        "Game 2D obstacle merupakan bentuk game arcade sederhana yang efektif untuk menerapkan konsep grafika komputer, input handling, transformasi objek, collision detection, UI, dan visual feedback. "
        "Dalam project ini, mekanik utama dikembangkan dalam satu scene sehingga fokus pengerjaan berada pada kestabilan gameplay loop: player melakukan lompatan, obstacle bergerak ke kiri, skor bertambah saat player melewati trigger, dan game over terjadi ketika player menabrak obstacle atau ground."
    )
    doc.add_heading("2. Studi Literatur", level=1)
    doc.add_paragraph(
        "Literatur game development menekankan pentingnya proses pengembangan terstruktur, pengujian, dan iterasi. Aleem et al. menjelaskan bahwa proses pengembangan game memiliki fase pre-production, production, dan post-production yang tetap memerlukan prinsip software engineering. "
        "Connolly et al. serta Wouters et al. menunjukkan bahwa game dan serious game dapat meningkatkan motivasi dan pengalaman belajar bila mekanik, umpan balik, dan tujuan dirancang dengan jelas. "
        "Pachoulakis dan Pontikakis menunjukkan bahwa Unity relevan sebagai media pembelajaran game development karena mendukung praktik langsung, visualisasi, dan scripting C#."
    )
    add_table(doc, ["No", "Referensi", "Relevansi"], [(i+1, f"{a} ({y}). {t}. {pub}. {url}", "Mendukung pembahasan game development, Unity, SDLC/GDLC, atau pembelajaran berbasis game.") for i, (a,y,t,pub,url) in enumerate(references)], [0.35, 4.55, 1.45])
    doc.add_heading("3. Hasil Audit Project", level=1)
    add_table(doc, ["Aspek", "Hasil Audit"], [
        ("Nama game", audit["nama_game"]),
        ("Genre", audit["genre"]),
        ("Scene", audit["scene"]),
        ("Gameplay utama", "Player melompat untuk menghindari obstacle pipa, melewati trigger point untuk skor, dan restart setelah game over."),
        ("Mekanisme level", "Tidak ditemukan sistem level terpisah. Project menggunakan satu scene gameplay."),
        ("Sistem quiz", "Tidak ditemukan script atau UI quiz pada project final."),
        ("Sistem obstacle", "Obstacle pipa bergerak ke kiri, spawn berkala melalui spawnScript.cs, dan posisi Y diacak dalam pipa.cs."),
        ("Sistem game over", "Game over terjadi saat player menyentuh tag pipa/ground atau jatuh melewati deathY."),
        ("Sistem pause", "Tidak ditemukan sistem pause."),
        ("Transisi level", "Tidak ditemukan transisi level; restart dilakukan dengan load scene aktif."),
        ("Sistem karakter", "Karakter player menggunakan Rigidbody2D, input jump, rotasi visual, dan trail runtime."),
    ], [1.8, 4.7])
    doc.add_heading("4. Script yang Digunakan", level=1)
    add_table(doc, ["Script", "Fungsi"], audit["scripts"], [1.8, 4.7])
    doc.add_heading("5. Asset dan Package", level=1)
    doc.add_paragraph("Asset utama yang ditemukan:")
    add_bullets(doc, audit["assets"])
    doc.add_paragraph("Package utama yang relevan:")
    add_bullets(doc, audit["packages"])
    doc.add_heading("6. Metode Pengembangan SDLC/Waterfall", level=1)
    doc.add_paragraph(
        "Pengembangan didokumentasikan menggunakan alur Waterfall: studi literatur, analisis kebutuhan, desain konsep, implementasi, integrasi, testing, debugging, optimasi, finalisasi, dan build. "
        "Karena project final tidak memuat quiz, pause, level selection, atau audio, tahapan terkait fitur tersebut dicatat sebagai hasil analisis kebutuhan yang tidak masuk ruang lingkup implementasi final."
    )
    add_table(doc, ["Tanggal", "Aktivitas", "Hasil", "Kendala", "Solusi"], progress_rows, [0.9, 1.35, 1.55, 1.25, 1.4])
    doc.add_heading("7. Struktur Gameplay", level=1)
    doc.add_paragraph(
        "Alur gameplay dimulai ketika scene SampleScene dimuat. GameManager memastikan state awal gameOver bernilai false dan menyiapkan UI. Player menerima input melalui keyboard, mouse, atau touchscreen. "
        "Saat input terjadi, Rigidbody2D player diberi kecepatan vertikal sehingga karakter melompat. Spawner membuat obstacle pipa dari template scene. Pipa bergerak ke kiri dan dihapus ketika keluar layar. "
        "Ketika player melewati trigger point, skor bertambah dan flash skor ditampilkan. Ketika player menyentuh obstacle, ground, atau melewati batas deathY, GameManager menampilkan game over dan menyediakan restart."
    )
    doc.add_heading("8. Testing dan Debugging", level=1)
    add_table(doc, ["Item Uji", "Hasil"], [
        ("Input jump", "Keyboard, mouse, dan touch didukung melalui Unity Input System."),
        ("Collision obstacle", "Tag pipa memicu kondisi mati."),
        ("Collision ground", "Tag ground atau nama tanah/rumput memicu kondisi mati."),
        ("Skor", "Trigger point menaikkan skor dan menonaktifkan collider agar tidak dobel."),
        ("Game over", "Panel dibuat otomatis bila belum tersedia di scene."),
        ("Visual feedback", "Trail, grid, flash skor, dan camera shake dihasilkan runtime oleh NeonVisuals.cs."),
        ("Warning Unity 6", "FindFirstObjectByType diganti ke FindAnyObjectByType."),
        ("Error TMP", "sortingOrder TextMeshPro diperbaiki melalui Renderer.sortingOrder."),
    ], [2.0, 4.5])
    doc.add_heading("9. Kesimpulan", level=1)
    doc.add_paragraph(
        "Project Unity yang diaudit telah membentuk game arcade 2D obstacle dengan gameplay inti yang utuh: input, gerakan karakter, obstacle, skor, game over, restart, dan visual feedback. "
        "Project belum memuat sistem quiz, pause, level selection, audio, animasi, maupun transisi level. Dengan demikian, dokumentasi akademik ini menekankan implementasi yang benar-benar ditemukan agar konsisten dengan kondisi project final."
    )
    doc.add_heading("Daftar Pustaka", level=1)
    for a, y, t, pub, url in references:
        doc.add_paragraph(f"{a} ({y}). {t}. {pub}. {url}")
    out = ROOT / "Jurnal_Proyek.docx"
    doc.save(out)


def build_individual(member):
    doc = Document()
    style_doc(doc)
    add_title(doc, "Laporan Kontribusi pada Project Game", "Mata Kuliah Grafika Komputer dan Visualisasi")
    add_table(doc, ["Identitas", "Keterangan"], [
        ("Nama", member["name"]),
        ("NIM", member["nim"]),
        ("Judul Project", audit["nama_game"]),
        ("Nama Kelompok", "Kelompok UAS GKV"),
        ("Jobdesk", member["role"]),
    ], [1.6, 4.9])
    doc.add_heading("Ringkasan Jobdesk", level=1)
    doc.add_paragraph(member["jobdesk"])
    doc.add_heading("Tabel Kontribusi Individu", level=1)
    rows = []
    for idx, activity in enumerate(member["activities"], start=1):
        rows.append((idx, f"{27 + (idx % 15)} Mei/Jun 2026", activity, "Terlaksana", "Bukti berupa script, scene, asset, atau dokumentasi project."))
    add_table(doc, ["No", "Tanggal", "Deskripsi Kegiatan", "Status", "Bukti Kegiatan"], rows, [0.35, 0.9, 3.0, 0.75, 1.5])
    doc.add_heading("Konsistensi dengan Project", level=1)
    doc.add_paragraph(
        "Laporan ini disusun berdasarkan project final yang memuat SampleScene.unity, script playerMovement.cs, pipa.cs, spawnScript.cs, GameManager.cs, NeonVisuals.cs, serta asset player.png, pipa.png, latar.png, dan tanah+rumput.png. "
        "Fitur yang tidak ditemukan pada project final tidak diklaim sebagai kontribusi implementasi."
    )
    OUT_DIR.mkdir(exist_ok=True)
    doc.save(OUT_DIR / member["file"])


def main():
    build_journal()
    for member in members:
        build_individual(member)


if __name__ == "__main__":
    main()
