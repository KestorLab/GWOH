# GWOH
## GLIBC Wrapper Of History
### Установка
Добавление библиотеки:
```bash
dotnet add package GWOH
```
Сборка из исходников:
```bash

git clone https://github.com/KestorLab/GWOH && cd GWOH/GlibcWrapper && dotnet build -c Release

```


> [!WARNING]
> Библиотека может адекватно и с предсказуемым результатом работать только на архитектуре linux x86-64, из за отличий флагов в функции open

### Быстрый старт
#### Вывести текст в консоль(без обёртки)
```csharp
using GlibcWrapper;
// 1-ый аргумент - файловый дескриптор(https://en.wikipedia.org/wiki/File_descriptor)
// 2-ой аргумент - указатель на данные(ReadOnlySpan<byte>, или обычный byte[])
// 3-ий аргумент - длина байтов с указателя(в nuint)
ReadOnlySpan<byte> buf = "Example Text"u8.ToArray();
GlibcMethods.WriteRaw(1, buf,(nuint)buf.Length);
```
#### Вывести текст в консоль(с более понятной обёрткой)
```csharp
using GlibcWrapper;
// Почти ровно как и Console.Write() 
GlibcMethods.Write("Example Text");
```
#### Записать int в файловый дескриптор
```csharp
using GlibcWrapper;
// 1-ый аргумент - файловый дескриптор
// 2-ой аргумент - данные 
GlibcMethods.WriteBinary(1, 1300);
```
#### Вывести текст в поток ошибок(с обёрткой)
```csharp
using GlibcWrapper;
// 1-ый аргумент - текст, работает как Write, но выводит в STDERR
GlibcMethods.WriteStderr("Example Error");
```
### Работа с файлами
#### Функция Open 
```csharp
using GlibcWrapper;
/* 1-ый аргумент - путь файла
 * 2-ой аргумент - Флаги OpenFlags, пишуться через | т.к это битовые маски(таблица OpenFlags ниже)
 * 3-ий аргумент - права доступа(требуються при указании OpenFlags.Create)
 */ 
int fd = GlibcMethods.Open("/tmp/examplefile", GlibcMethods.OpenFlags.MWriteOnly 
                                      | GlibcMethods.OpenFlags.Create
                                      | GlibcMethods.OpenFlags.Exclusive,
                                        0x1A4/*0644*/
                                      );
```
#### Закрытие файлового дескриптора
```csharp 
using GlibcWrapper;
int fd = <получение файлового дескриптора через open>
GlibcMethods.Close(fd);
```

#### OpenFlags
| Название флага | Название флага в glibc | Шестнадцатиричное число флага| Описание |
|---|---|---|---|
| Create | O_CREAT | 0x0040 | Создаёт файл при его отсудсвии **(требует указания mode)**
| Exclusive | O_EXCL | 0x0080 | Гарантирует создания нового файла, при существовании файла вернёт -1 |
| NoCtty | O_NOCTTY | 0x0100 | При открытии терминала(tty), не даёт этому терминалу стать управляюшим текушего процесса |
| Truncate | O_TRUNC | 0x0200 | Срезает размер файла до 0 байт перед его открытием |
| Append | O_APPEND | 0x0400 | Пишет данные в конец файла |
| NonBlock | O_NONBLOCK | 0x0800 | При отсутсвии данных для чтения, вернёт 11 в errno |
| Sync | O_SYNC | 0x101000 | Включает синхронный ввод-вывод |
| CloseOnExec | O_CLOEXEC | 0x80000 | При открытии новой программы, закроет для неё этот файловый дескриптор |
| MReadOnly | O_RDONLY | 0x0000 | Режим только чтения файла |
| MWriteOnly | O_WRONLY | 0x0001 | Режим только записи в файл |
| MReadWrite | O_RDWR | 0x0002 | Режим и записи, и чтения файла |