# Описание пуша в GitHub

# Что было сделано
- Инициализирован локальный Git-репозиторий: `git init`
- Создан файл `README.md` и выполнен первый коммит
- Локальный репозиторий привязан к удалённому:
  `git remote add origin https://github.com/Wolias/Lab3-MarkdownLaTeX_Podbereznikov.git
- Выполнен первый пуш: `git push -u origin master`

# Информация о пуше
- Ветка: `master`
- Создана новая ветка на удалённом репозитории: `* [new branch] master -> master`
- Локальная ветка настроена на отслеживание `origin/master`

# Разбор вывода git push
1. **Enumerating objects: 3** — найдено 3 объекта Git: 1 blob (README.md) + 1 tree + 1 commit.
2. **Counting objects: 100% (3/3)** — Git сжал и подготовил объекты.
3. **Writing objects: 100% (3/3), 242 bytes** — отправлено 242 байта (файл пустой).
4. **Total 3, Delta 0, Reused 0, Pack-reused 0** — первый пуш, дельта-компрессия не применялась.

#  Результат
- Удалённый репозиторий: https://github.com/Wolias/Lab3-MarkdownLaTeX_Podbereznikov.git
- Ветка `master` успешно запушена и отслеживает `origin/master`.