import flet as ft

def main_page(page:ft.Page):
    page.title = "Моё первое приложение"
    
    text_hello = ft.Text("Нажми на кнопку")

    name_input = ft.TextField()

    count = 0

    def on_button_click():
        nonlocal count 
        count += 1
        text_hello.value = f'Нажато: {count} раз'

    elavated_button = ft.ElevatedButton('count', icon = ft.Icons.NUMBERS, color=ft.Colors.RED, icon_color=ft.Colors.GREEN, on_click=on_button_click)

    page.add(text_hello, name_input, elavated_button)


ft.app(main_page)