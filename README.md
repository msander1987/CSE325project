# CSE 325 - .NET Blazor Project (Peret)

## Project Overview
This repository contains **Peret**, a full-stack scripture study web application developed for the CSE 325 course at BYU-Idaho. The application is built using the .NET 8 technology stack, Blazor Interactive Server, and SQLite, helping users track their personal reading campaigns, take study notes, create custom quiz questions, and practice through interactive trivia games.

## Developer
- **Julio Martin Sander**
#



# Documentation:

# Peret - User Documentation

## Welcome to Peret

Peret is a simple web application designed to help you read the scriptures, track your personal study campaigns, write notes, and test your knowledge through solo trivia games. You do not need any technical knowledge to use it—just create an account and start studying.

---

## Getting Started

### 1. Create an Account and Log In

1. Open the Peret web application in your browser.
2. Click **Register** in the top navigation bar to create a new account with your email and password, or click **Log In** if you already have one.
3. Once signed in, you will land on the **Home** page, where you can jump straight into **Read Scriptures** or **Play Trivia**.

---

## Main Tasks

### 2. Read Scriptures and Track Your Campaign

1. Click **Read** (or **Read Scriptures** on the Home page).
2. Select the book and chapter you want to read.
3. As you read, update your progress so Peret remembers where you left off in your current campaign.
4. While studying a chapter, you can also write personal study notes or save your own multiple-choice questions to practice later.

### 3. Play Chapter Quest (Trivia)

**Chapter Quest** challenges you to identify which book and chapter a scripture passage comes from.

1. Go to **Trivia** and click **Play Chapter Quest**.
2. Enter your **Player or Team Name**.
3. Choose a **Difficulty Level**:
   * **Easy:** Shows the first 6 verses of the chapter.
   * **Medium:** Shows the first 3 verses of the chapter.
   * **Hard:** Shows a single random verse from the chapter.
4. Choose the **Number of Questions** (5, 10, or 15) and click **Start Solo Game**.
5. Read the passage, select the **Book** and **Chapter** from the dropdowns, and click **Submit Guess** before the 60-second timer runs out.

### 4. Play Scripture Quiz (Trivia)

**Scripture Quiz** lets you practice using the multiple-choice questions you created during your reading campaigns.

1. Go to **Trivia** and click **Play Scripture Quiz**.
2. Enter your **Player or Team Name**.
3. Choose your **Campaign Scope** (current campaign only or all campaigns).
4. Pick a **Study Filter** (from start to your current reading progress, last 7 days, last 30 days, a specific book, or all matching questions).
5. Select the **Number of Questions** and click **Start Solo Game**.
6. Click the correct answer within 60 seconds.
7. At the end of the game, view your final score and click **Play Again** or **Back to Modes**.

### 5. How Scoring Works

In **Chapter Quest**, points are awarded based on how close your guessed chapter is to the actual chapter across the book sequence:

* **Exact chapter:** 10 points
* **1 chapter away:** 5 points
* **2 chapters away:** 4 points
* **3 chapters away:** 3 points
* **4 chapters away:** 2 points
* **5 chapters away:** 1 point
* **6 or more chapters away:** 0 points

In **Scripture Quiz**, every correct multiple-choice answer earns **10 points**, while incorrect answers, timeouts, or forfeited questions award **0 points**.

---

## Common Issues & Quick Tips

* **No questions appear when starting Scripture Quiz:** This happens if you haven't created custom questions yet or if your selected filters (such as campaign or timeframe) don't match any saved questions. Try changing the **Study Filter** to **All Matching Questions** or switching **Campaign Scope** to **All Campaigns**.
* **A question was marked as forfeited (0 points) before time ran out:** To keep trivia rounds fair, Peret checks if you leave or switch browser tabs during an active question. Stay on the trivia screen until you submit your answer.
* **Buttons do not respond right after opening the page:** Wait a second for the page connection to finish loading, or refresh the browser tab if your internet connection briefly dropped.