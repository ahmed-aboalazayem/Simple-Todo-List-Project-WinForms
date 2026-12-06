<div align="center">

# 📝 Simple Todo List – Windows Forms

### A clean desktop app for managing daily tasks, priorities, and progress

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

</div>

A simple and user-friendly **Todo List desktop application** built with **C# and Windows Forms (.NET Framework 4.8)**. It lets you manage daily tasks, assign priorities, track completion progress, and monitor task statistics through a clean and intuitive graphical interface.

---

## 📑 Table of Contents

- [Screenshots](#-screenshots)
- [Features](#-features)
- [Keyboard Shortcuts](#%EF%B8%8F-keyboard-shortcuts)
- [Technologies Used](#%EF%B8%8F-technologies-used)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Project Purpose](#-project-purpose)
- [Author](#-author)

---

## 📸 Screenshots

### 🏠 Main Interface

<p align="center">
  <img src="project-screenshots/01_Main_Interface.png" alt="Main Interface" width="70%">
</p>

### ✅ Tasks, Priorities & Progress

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Task Management & Priorities</strong><br>
      <img src="project-screenshots/02_Tasks_And_Priorities.png" alt="Tasks and Priorities" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Task Progress Tracking</strong><br>
      <img src="project-screenshots/03_Tasks_Progress.png" alt="Tasks Progress" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>All Tasks Completed</strong><br>
      <img src="project-screenshots/04_All_Tasks_Completed.png" alt="All Tasks Completed" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Input Validation</strong><br>
      <img src="project-screenshots/06_Input_Validation.png" alt="Input Validation" width="100%">
    </td>
  </tr>
</table>

### 🗑️ Delete Confirmations

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Delete Selected Task</strong><br>
      <img src="project-screenshots/05_1_Delete_Confirmation_For_Delete_Selected_Task.png" alt="Delete Selected Task" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Delete All Tasks</strong><br>
      <img src="project-screenshots/05_Delete_Confirmation_For_Delete_All_Tasks.png" alt="Delete All Tasks" width="100%">
    </td>
  </tr>
</table>

---

## ✨ Features

| Feature | Description |
| --- | --- |
| **Add Tasks** | Add new tasks using the input field or by pressing `Enter`. |
| **Task Priorities** | Assign **Low**, **Medium**, or **High** priority to each task. |
| **Task Completion** | Mark individual tasks as completed using checkboxes. |
| **Check All / Uncheck All** | Change the completion status of all tasks at once. |
| **Remove Selected Task** | Delete a specific task after a confirmation dialog. |
| **Remove All Tasks** | Clear the entire list after confirmation. |
| **Progress Tracking** | Calculate and display the completion percentage using a ProgressBar. |
| **Task Statistics** | Show the total, completed, and in-progress task counts. |
| **Input Validation** | Prevent adding empty or whitespace-only tasks. |

## ⌨️ Keyboard Shortcuts

| Key | Action |
| --- | --- |
| `Enter` | Add a new task |
| `Escape` | Clear the task input field |

---

## 🛠️ Technologies Used

| Technology | Usage |
| --- | --- |
| **C#** | Programming language |
| **Windows Forms (WinForms)** | Desktop user interface |
| **.NET Framework 4.8** | Target framework |
| **Visual Studio** | Development environment |

---

## 🚀 Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio with **.NET Framework 4.8** development support.
- .NET Framework 4.8 Developer Pack.

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/ahmed-aboalazayem/Simple-Todo-List-Project-WinForms.git
```

**2. Navigate to the project directory**

```bash
cd Simple-Todo-List-Project-WinForms
```

**3. Open the solution**

Open `SimpleTodoList.slnx` using Visual Studio.

**4. Build and run**

Press **Ctrl + F5** to build and run the application.

---

## 📁 Project Structure

```text
SimpleTodoList/
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── App.config
├── SimpleTodoList.csproj
├── SimpleTodoList.slnx
│
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.Designer.cs
│   ├── Resources.resx
│   └── Settings.settings
│
├── Resources/
│   └── To do list-rafiki.png
│
└── project-screenshots/
    ├── 01_Main_Interface.png
    ├── 02_Tasks_And_Priorities.png
    ├── 03_Tasks_Progress.png
    ├── 04_All_Tasks_Completed.png
    ├── 05_1_Delete_Confirmation_For_Delete_Selected_Task.png
    ├── 05_Delete_Confirmation_For_Delete_All_Tasks.png
    └── 06_Input_Validation.png
```

---

## 🎯 Project Purpose

This project was developed as a practical exercise to improve my understanding of C# and Windows Forms development.

It focuses on practicing:

- Windows Forms controls
- Event handling
- Methods and code organization
- Collections
- Input validation

---

## 👨‍💻 Author

**Ahmed Aboalazayem**

- GitHub: [@ahmed-aboalazayem](https://github.com/ahmed-aboalazayem)
