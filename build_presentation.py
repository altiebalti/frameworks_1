#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Генератор презентації проєкту (2D top-down shooter, Unity 6)."""

from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR

# --- Палітра (темна "ігрова" тема) ---
BG      = RGBColor(0x1E, 0x1E, 0x2E)   # темний фон
PANEL   = RGBColor(0x28, 0x28, 0x3C)   # панель
ACCENT  = RGBColor(0xF4, 0xA2, 0x59)   # бурштиновий акцент
TEAL    = RGBColor(0x4E, 0xCD, 0xC4)   # бірюзовий
TEXT    = RGBColor(0xEC, 0xEC, 0xF0)   # світлий текст
MUTED   = RGBColor(0xA0, 0xA0, 0xB8)   # приглушений

SW, SH = Inches(13.333), Inches(7.5)   # 16:9

prs = Presentation()
prs.slide_width  = SW
prs.slide_height = SH
BLANK = prs.slide_layouts[6]


def solid(shape, color):
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()


def add_bg(slide):
    r = slide.shapes.add_shape(1, 0, 0, SW, SH)
    solid(r, BG)
    r.shadow.inherit = False
    return r


def textbox(slide, l, t, w, h, anchor=MSO_ANCHOR.TOP):
    tb = slide.shapes.add_textbox(l, t, w, h)
    tf = tb.text_frame
    tf.word_wrap = True
    tf.vertical_anchor = anchor
    return tf


def set_run(run, text, size, color, bold=False, italic=False, font="Calibri"):
    run.text = text
    f = run.font
    f.size = Pt(size)
    f.color.rgb = color
    f.bold = bold
    f.italic = italic
    f.name = font


def title_bar(slide, title, num):
    bar = slide.shapes.add_shape(1, Inches(0), Inches(0), SW, Inches(1.25))
    solid(bar, PANEL)
    bar.shadow.inherit = False
    # акцентна смужка
    acc = slide.shapes.add_shape(1, Inches(0), Inches(1.25), SW, Inches(0.08))
    solid(acc, ACCENT)
    acc.shadow.inherit = False
    tf = textbox(slide, Inches(0.6), Inches(0), Inches(11.5), Inches(1.25), MSO_ANCHOR.MIDDLE)
    p = tf.paragraphs[0]
    set_run(p.add_run(), title, 30, TEXT, bold=True)
    # номер слайда
    nt = textbox(slide, Inches(12.2), Inches(0), Inches(0.9), Inches(1.25), MSO_ANCHOR.MIDDLE)
    np = nt.paragraphs[0]
    np.alignment = PP_ALIGN.RIGHT
    set_run(np.add_run(), num, 18, ACCENT, bold=True)


def bullets(slide, items, left=Inches(0.8), top=Inches(1.7),
            width=Inches(11.7), size=20, gap=10):
    tf = textbox(slide, left, top, width, Inches(5.4))
    first = True
    for level, text, color in items:
        p = tf.paragraphs[0] if first else tf.add_paragraph()
        first = False
        p.space_after = Pt(gap)
        p.level = level
        bullet = "▸ " if level == 0 else "•  "
        r1 = p.add_run()
        set_run(r1, bullet, size, ACCENT if level == 0 else TEAL, bold=True)
        r2 = p.add_run()
        set_run(r2, text, size if level == 0 else size - 2,
                color, bold=(level == 0))


# ---------------- Слайд 1: Титульний ----------------
s = prs.slides.add_slide(BLANK)
add_bg(s)
panel = s.shapes.add_shape(1, Inches(1.0), Inches(2.0), Inches(11.33), Inches(3.5))
solid(panel, PANEL)
panel.shadow.inherit = False
acc = s.shapes.add_shape(1, Inches(1.0), Inches(2.0), Inches(0.18), Inches(3.5))
solid(acc, ACCENT)
acc.shadow.inherit = False

tf = textbox(s, Inches(1.5), Inches(2.2), Inches(10.5), Inches(3.1), MSO_ANCHOR.MIDDLE)
p = tf.paragraphs[0]
set_run(p.add_run(), "2D Top-Down Shooter", 46, TEXT, bold=True)
p2 = tf.add_paragraph(); p2.space_before = Pt(6)
set_run(p2.add_run(), "Ігровий проєкт на Unity 6", 24, ACCENT)
p3 = tf.add_paragraph(); p3.space_before = Pt(22)
set_run(p3.add_run(), "Курсова робота з дисципліни «Фреймворки»", 18, MUTED)

ft = textbox(s, Inches(1.5), Inches(5.7), Inches(10.5), Inches(1.2))
fp = ft.paragraphs[0]
set_run(fp.add_run(), "Виконав: Олександр Тимченко", 20, TEXT, bold=True)
fp2 = ft.add_paragraph()
set_run(fp2.add_run(), "Група ТК-31", 18, MUTED)

# ---------------- Слайд 2: Мета та ідея ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Мета та ідея проєкту", "2")
bullets(s, [
    (0, "Розробити завершений ігровий цикл у жанрі top-down shooter", TEXT),
    (1, "Вид зверху, керування персонажем у реальному часі", MUTED),
    (0, "Суть гри", TEXT),
    (1, "Гравець з'являється в кімнаті, по периметру якої спавняться вороги", MUTED),
    (1, "Рух WASD, прицілювання мишею, стрільба — знищення ворогів", MUTED),
    (1, "За кожного знищеного ворога нараховуються очки (Score)", MUTED),
    (1, "Гра триває, доки гравець не втратить усе здоров'я", MUTED),
    (0, "Навчальна мета", TEXT),
    (1, "Опанувати рушій Unity, мову C# та компонентну архітектуру", MUTED),
])

# ---------------- Слайд 3: Технології ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Технології та інструменти", "3")
bullets(s, [
    (0, "Рушій: Unity 6 (версія 6000.4.1f1)", TEXT),
    (0, "Мова програмування: C#", TEXT),
    (0, "Unity Input System — обробка керування", TEXT),
    (1, "Рух (WASD), позиція курсора, постріл (ЛКМ)", MUTED),
    (0, "TextMesh Pro — текст інтерфейсу (HUD, Game Over)", TEXT),
    (0, "Фізика 2D: Rigidbody2D, Collider2D, тригери", TEXT),
    (0, "Графіка: Tileset та topdown_shooter sprites", TEXT),
    (1, "Спрайти руху по 8 напрямках, анімація смерті", MUTED),
])

# ---------------- Слайд 4: Архітектура ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Архітектура: власні класи", "4")
bullets(s, [
    (0, "PlayerController — рух, прицілювання, стрільба, здоров'я, анімація", TEXT),
    (0, "Enemy — переслідування гравця, обхід перешкод, анімація, очки", TEXT),
    (0, "EnemySpawner — періодичний спавн ворогів по краях кімнати", TEXT),
    (0, "Bullet — шкода ворогу при влучанні, знищення об стіну", TEXT),
    (0, "GameManager — сінглтон сесії: рахунок, Game Over, рестарт", TEXT),
    (0, "GameUI — оновлення HUD (сердечка, Score), панель Game Over", TEXT),
    (0, "MainMenu — кнопки Play / About / Quit", TEXT),
], size=19, gap=12)

# ---------------- Слайд 5: Керування та анімація ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Керування та анімація персонажа", "5")
bullets(s, [
    (0, "Рух персонажа через Rigidbody2D (WASD)", TEXT),
    (0, "Прицілювання за курсором миші", TEXT),
    (1, "Напрямок визначається кутом між героєм і курсором", MUTED),
    (0, "Покадрова анімація руху по 8 напрямках", TEXT),
    (1, "Північ, південь, боки та 4 діагоналі (з віддзеркаленням спрайта)", MUTED),
    (0, "Стрільба з обмеженням темпу (fireRate = 0.2 c)", TEXT),
    (0, "Здоров'я з періодом невразливості після удару", TEXT),
    (1, "Спрайт миготить упродовж 1 секунди невразливості", MUTED),
])

# ---------------- Слайд 6: Бойова система та ШІ ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Бойова система та ШІ ворогів", "6")
bullets(s, [
    (0, "Спавн ворогів", TEXT),
    (1, "Періодична поява у випадкових точках по краях кімнати", MUTED),
    (1, "Обмеження одночасної кількості (maxEnemies)", MUTED),
    (0, "Поведінка ворога", TEXT),
    (1, "Переслідування гравця по найкоротшому шляху", MUTED),
    (1, "Детекція застрягання (stuck detection) + тимчасовий обхід перешкод", MUTED),
    (0, "Бій", TEXT),
    (1, "Кулі завдають шкоди; ворог програє анімацію смерті", MUTED),
    (1, "Контакт із ворогом завдає шкоди гравцю", MUTED),
])

# ---------------- Слайд 7: Інтерфейс ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Інтерфейс користувача (UI)", "7")
bullets(s, [
    (0, "HUD у реальному часі", TEXT),
    (1, "Здоров'я — символи сердечок ♥ / ♡", MUTED),
    (1, "Рахунок (Score), що зростає за знищених ворогів", MUTED),
    (0, "Екран Game Over", TEXT),
    (1, "Зупинка часу, підсумковий рахунок, кнопка рестарту", MUTED),
    (0, "Головне меню", TEXT),
    (1, "Play — завантаження ігрової сцени (SampleScene)", MUTED),
    (1, "About — інформація про гру; Quit — вихід", MUTED),
])

# ---------------- Слайд 8: Демонстрація ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Демонстрація", "8")
# рамка під скриншот
ph = s.shapes.add_shape(1, Inches(0.8), Inches(1.8), Inches(7.3), Inches(4.9))
solid(ph, PANEL); ph.shadow.inherit = False
pht = ph.text_frame; pht.word_wrap = True
pht.vertical_anchor = MSO_ANCHOR.MIDDLE
php = pht.paragraphs[0]; php.alignment = PP_ALIGN.CENTER
set_run(php.add_run(), "[ Місце для скриншота / GIF геймплея ]", 18, MUTED, italic=True)
# блок з посиланням на відео
bullets(s, [
    (0, "Відео-демонстрація геймплея", TEXT),
    (1, "Посилання: ____________________", ACCENT),
    (1, "(YouTube або хмарне сховище —", MUTED),
    (1, "  додати, якщо захист не відбувся на парі)", MUTED),
    (0, "Що показати наживо", TEXT),
    (1, "Рух і стрільбу, спавн ворогів,", MUTED),
    (1, "набір очок та екран Game Over", MUTED),
], left=Inches(8.4), top=Inches(1.9), width=Inches(4.4), size=17, gap=8)

# ---------------- Слайд 9: Підсумки ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
title_bar(s, "Підсумки", "9")
bullets(s, [
    (0, "Реалізовано завершений ігровий цикл top-down shooter", TEXT),
    (0, "Створено 7 власних компонентів (MonoBehaviour)", TEXT),
    (0, "Опановано рушій Unity 6, мову C# та компонентний підхід", TEXT),
    (0, "Засвоєно роботу з фізикою 2D, Input System і TextMesh Pro", TEXT),
    (0, "Напрямки розвитку", TEXT),
    (1, "Різні типи ворогів і види зброї", MUTED),
    (1, "Система рівнів та підвищення складності", MUTED),
    (1, "Звук, музика та збереження рекорду", MUTED),
])

# ---------------- Слайд 10: Завершальний ----------------
s = prs.slides.add_slide(BLANK); add_bg(s)
panel = s.shapes.add_shape(1, Inches(0), Inches(2.8), SW, Inches(1.9))
solid(panel, PANEL); panel.shadow.inherit = False
acc = s.shapes.add_shape(1, Inches(0), Inches(2.72), SW, Inches(0.08))
solid(acc, ACCENT); acc.shadow.inherit = False
tf = textbox(s, Inches(1), Inches(2.8), Inches(11.33), Inches(1.9), MSO_ANCHOR.MIDDLE)
p = tf.paragraphs[0]; p.alignment = PP_ALIGN.CENTER
set_run(p.add_run(), "Дякую за увагу!", 40, TEXT, bold=True)
p2 = tf.add_paragraph(); p2.alignment = PP_ALIGN.CENTER
set_run(p2.add_run(), "Олександр Тимченко · Група ТК-31", 20, ACCENT)

prs.save("Презентація_проєкту.pptx")
print("Готово: Презентація_проєкту.pptx, слайдів:", len(prs.slides._sldIdLst))
