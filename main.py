import flet as ft
from datetime import datetime

def main_page(page: ft.Page):
    page.title = 'Моё первое приложение'
    page.theme_mode = ft.ThemeMode.LIGHT

    text_hello = ft.Text(value='Hello world')
    text_hello.value = 'Hello Geeks'

    greeting_history = []
    history_text = ft.Text(value='История приветствий: ')

    favorite = []
    favorite_text = ft.Text(value = 'Любимые имена: ')

    def on_button_click(_):
        time = datetime.now()
        name = name_input.value

        if name:
            text_hello.color = None
            text_hello.value = f"{time.strftime('%Y:%m:%d - %H:%M:%S')} - Привет, {name}!"

            name_input.value = None

            greeting_history.append(name)
            
            if len(greeting_history) > 5:
                del greeting_history[0]

            history_text.value = "История приветствий\n" + '\n'.join(greeting_history)
        else: 
            text_hello.color = ft.Colors.RED
            text_hello.value = 'Введите имя'
            print('Ничего не ввели')
        page.update()
    
    def clear_history(_):
        greeting_history.clear()
        history_text.value = 'История приветствий: '
        page.update()

    def toggle_theme(_):
        if page.theme_mode == ft.ThemeMode.LIGHT:
            page.theme_mode = ft.ThemeMode.DARK
        else:
            page.theme_mode = ft.ThemeMode.LIGHT
        page.update()

    def favorite_names(_):
        if greeting_history:
            favorite.append(greeting_history[-1])
            favorite_text.value = "Любимые имена:\n" + '\n'.join(favorite)
        else:
            text_hello.value = 'Введите имя'
        page.update()
    
    def hide_history(_):
        if history_text.visible:
            history_text.visible = False
        else:
            history_text.visible = True
        page.update()

    name_input = ft.TextField(on_submit=on_button_click, label='Введите имя', expand=True)
    elavated_button = ft.ElevatedButton('send', icon=ft.Icons.SEND, color=ft.Colors.RED, 
                                        icon_color=ft.Colors.GREEN, on_click=on_button_click)
    
    theme_button = ft.IconButton(icon=ft.Icons.BRIGHTNESS_6, on_click=toggle_theme)
    clear_button = ft.ElevatedButton('Очистить историю', on_click=clear_history)
    favorite_button = ft.ElevatedButton('Добавить в избранное', color=ft.Colors.RED, on_click=favorite_names)
    history_button = ft.ElevatedButton('Скрыть/Показать историю', icon=ft.Icons.VISIBILITY, on_click = hide_history)

    main_object = ft.Row([name_input, elavated_button, theme_button])
    history_row = ft.Row([history_text, clear_button,favorite_button, history_button])
    favorite_row = ft.Row([favorite_text])

    page.add(text_hello, main_object, history_row, favorite_row)

ft.app(main_page)
