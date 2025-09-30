Imports System.Windows.Forms.VisualStyles

Public Class history
    'declaration of varables to be used throughout the class
    Dim score As Int32 = 0
    Dim questionList(5) As String
    Dim questionCount As Int32 = 1
    Dim possibleQuestions(14) As String
    Dim incorrectList As New List(Of String)
    Dim questionMax As Int32 = 0
    Private Sub history_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'generation of main display items (score text, question number text)
        questionNumber.Text = "Q." + CStr(questionCount)
        scoreText.Text = CStr(score) + "/5"

        ' initializes the pool of 15 possible questions
        questionArrayGenerator()



        Dim randnum As New Random
        Dim name As String
        Dim counter As Int32
        Dim innerCounter As Int32

        'random selection of 5 question from the 15 question pool
        For counter = 0 To 5
            questionList(counter) = possibleQuestions(randnum.Next(15))

        Next

        'prevents repeating questions
        For counter = 0 To 5

            If counter = 0 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(1) Or questionList(counter) = questionList(2) Or questionList(counter) = questionList(3) Or questionList(counter) = questionList(4) Or questionList(counter) = questionList(5)
            End If

            If counter = 1 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(0) Or questionList(counter) = questionList(2) Or questionList(counter) = questionList(3) Or questionList(counter) = questionList(4) Or questionList(counter) = questionList(5)
            End If

            If counter = 2 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(1) Or questionList(counter) = questionList(0) Or questionList(counter) = questionList(3) Or questionList(counter) = questionList(4) Or questionList(counter) = questionList(5)
            End If

            If counter = 3 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(1) Or questionList(counter) = questionList(2) Or questionList(counter) = questionList(0) Or questionList(counter) = questionList(4) Or questionList(counter) = questionList(5)
            End If

            If counter = 4 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(1) Or questionList(counter) = questionList(2) Or questionList(counter) = questionList(3) Or questionList(counter) = questionList(0) Or questionList(counter) = questionList(5)
            End If

            If counter = 5 Then
                Do
                    questionList(counter) = possibleQuestions(randnum.Next(15))
                Loop While questionList(counter) = questionList(1) Or questionList(counter) = questionList(2) Or questionList(counter) = questionList(3) Or questionList(counter) = questionList(4) Or questionList(counter) = questionList(0)
            End If

        Next
        question.Text = questionList(0)
        optionsGenerator() ' used all throughout the program. Ensures that the answers (the text on the button) always corresponds to the current question

    End Sub
    Private Sub questionArrayGenerator()
        'pool of 15 questions inititialized

        possibleQuestions(0) = "What date was the Boston Tea Party?"
        possibleQuestions(1) = "Which presidents died on July 4th?"
        possibleQuestions(2) = "Who was the 22nd president?"
        possibleQuestions(3) = "On What date did the Civil War begin?"
        possibleQuestions(4) = "Who were the authors of the Federalist Papers?"
        possibleQuestions(5) = "How many presidents have been assassinated?"
        possibleQuestions(6) = "On what date did the war of 1812 end?"
        possibleQuestions(7) = "Where was George Washington born?"
        possibleQuestions(8) = "How did Alexander Hamilton die?"
        possibleQuestions(9) = "What was the 13th state to enter the US?"
        possibleQuestions(10) = "What moto convinced Americans that it was their God given destiny to rule North America?"
        possibleQuestions(11) = "Who was the first black senator?"
        possibleQuestions(12) = "What date did the American Revolution end?"
        possibleQuestions(13) = "How many amendments are there to the Constituion?"
        possibleQuestions(14) = "When did the US stop having a national bank?"

    End Sub

    'initializes the text on the buttons so that the available answers correspond to the question
    Private Sub optionsGenerator()

        If question.Text = "What date was the Boston Tea Party?" Then
            option1.Text = "December 16, 1770"
            option2.Text = "December 6, 1773"
            option3.Text = "December 16, 1773"
            option4.Text = "December 6, 1773"
        End If

        If question.Text = "Which presidents died on July 4th?" Then
            option1.Text = "A) Abraham Lincoln, Thomas Jefferson, and George Washington"
            option2.Text = "B) James Monroe, Abraham Lincoln, and John Adams"
            option3.Text = "C) James Monroe, Thomas Jefferson, and John Adams"
            option4.Text = "D) Abraham Lincoln, Thomas Jefferson, and John Adams"
        End If

        If question.Text = "Who was the 22nd president?" Then
            option1.Text = "Grover Cleveland"
            option2.Text = "Chester Arthur"
            option3.Text = "Benjamin Harrison"
            option4.Text = "Rutherford B. Hayes"
        End If

        If question.Text = "On What date did the Civil War begin?" Then
            option1.Text = "April 16, 1862"
            option2.Text = "April 16, 1861"
            option3.Text = "April 12, 1861"
            option4.Text = "April 12, 1862"
        End If


        If question.Text = "Who were the authors of the Federalist Papers?" Then
            option1.Text = "Thomas Jefferson, James Madison, Alexander Hamilton"
            option2.Text = "Jon Jay, James Madison, Alexander Hamilton"
            option3.Text = "Jon Jay, Thomas Jefferson, Alexander Hamilton"
            option4.Text = "Thomas Jefferson, James Madison, Jon Jay"
        End If

        If question.Text = "How many presidents have been assassinated?" Then
            option1.Text = "4"
            option2.Text = "3"
            option3.Text = "5"
            option4.Text = "2"
        End If


        If question.Text = "On what date did the war of 1812 end?" Then
            option1.Text = "February 15, 1813"
            option2.Text = "February 15, 1812"
            option3.Text = "February 15, 1814"
            option4.Text = "February 15, 1815"
        End If


        If question.Text = "Where was George Washington born?" Then
            option1.Text = "Virginia"
            option2.Text = "Massachussetts"
            option3.Text = "Delaware"
            option4.Text = "Britain"
        End If


        If question.Text = "How did Alexander Hamilton die?" Then
            option1.Text = "lead poisoning"
            option2.Text = "viral infection"
            option3.Text = "gunshot wound"
            option4.Text = "stab wound"
        End If


        If question.Text = "What was the 13th state to enter the US?" Then
            option1.Text = "Pennsylvania"
            option2.Text = "Rhode Island"
            option3.Text = "Maryland"
            option4.Text = "Maine"
        End If

        If question.Text = "What moto convinced Americans that it was their God given destiny to rule North America?" Then
            option1.Text = "Dont Tread on Me"
            option2.Text = "No taxation without representation"
            option3.Text = "Home of the brave"
            option4.Text = "Manifest Destiny"
        End If

        If question.Text = "Who was the first black senator?" Then
            option1.Text = "Federick Douglass"
            option2.Text = "Robert Smalls"
            option3.Text = "Joseph Rainey"
            option4.Text = "Hiram Revels"
        End If

        If question.Text = "What date did the American Revolution end?" Then
            option1.Text = "November 3, 1780"
            option2.Text = "September 3, 1780"
            option3.Text = "November 3, 1783"
            option4.Text = "September 3, 1783"
        End If

        If question.Text = "How many amendments are there to the Constituion?" Then
            option1.Text = "25"
            option2.Text = "27"
            option3.Text = "22"
            option4.Text = "26"
        End If

        If question.Text = "When did the US stop having a national bank?" Then
            option1.Text = "1930"
            option2.Text = "2021"
            option3.Text = "1836"
            option4.Text = "1989"
        End If




    End Sub
    ' process whether or not the user got the question right based on which option they chose and what the question was
    Private Sub option1_Click(sender As Object, e As EventArgs) Handles option1.Click
        If question.Text = "Where was George Washington born?" Or question.Text = "How many presidents have been assassinated?" Or question.Text = "Who was the 22nd president?" Then
            answerCorrect() ' calls the method that increases score, and updates the page

        Else
            incorrectList.Add(question.Text) 'adds question missed into a list
            answerIncorrect() ' calls the method that does not increase the score, and updates the page

        End If
        closeCheck() ' checks to see if the user has answered all 5 questions 
    End Sub

    Private Sub option2_Click(sender As Object, e As EventArgs) Handles option2.Click
        If question.Text = "Who were the authors of the Federalist Papers?" Or question.Text = "What was the 13th state to enter the US?" Or question.Text = "How many amendments are there to the Constituion?" Then
            answerCorrect()

        Else
            incorrectList.Add(question.Text)
            answerIncorrect()

        End If

        closeCheck()
    End Sub

    Private Sub option3_Click(sender As Object, e As EventArgs) Handles option3.Click
        If question.Text = "What date was the Boston Tea Party?" Or question.Text = "On What date did the Civil War begin?" Or question.Text = "How did Alexander Hamilton die?" Or question.Text = "When did the US stop having a national bank?" Or question.Text = "Which presidents died on July 4th?" Then
            answerCorrect()

        Else
            incorrectList.Add(question.Text)
            answerIncorrect()

        End If

        closeCheck()
    End Sub

    Private Sub option4_Click(sender As Object, e As EventArgs) Handles option4.Click
        If question.Text = "What date did the American Revolution end?" Or question.Text = "Who was the first black senator?" Or question.Text = "What moto convinced Americans that it was their God given destiny to rule North America?" Or question.Text = "On what date did the war of 1812 end?" Then
            answerCorrect()


        Else
            incorrectList.Add(question.Text)
            answerIncorrect()

        End If

        closeCheck()
    End Sub

    'updates the score and the page
    Private Sub answerCorrect()
        score = score + 1
        scoreText.Text = CStr(score) + "/5"
        questionCount = questionCount + 1
        questionNumber.Text = "Q." + CStr(questionCount)
        question.Text = questionList(questionCount - 1)
        optionsGenerator()

    End Sub
    'updates the score and the page
    Private Sub answerIncorrect()
        questionCount = questionCount + 1
        questionNumber.Text = "Q." + CStr(questionCount)
        question.Text = questionList(questionCount - 1)
        optionsGenerator()

    End Sub

    'updates the page again to either congratulate the user for the perfect score or allow the user to see their feedback
    Private Sub closeCheck()
        If questionCount = 6 And incorrectList.Count() = 0 Then
            GroupBox1.Visible = False
            resultsBox.Visible = True
            Label4.Visible = True
            Label4.Text = "Perfect Score! Thanks for playing!"
            Label1.Visible = False
            question2.Visible = False
            Label6.Visible = False
            feedback.Visible = False
            nextButton.Visible = False
            PictureBox1.Visible = False
            PictureBox3.Visible = True
            PictureBox4.Visible = True
            PictureBox5.Visible = True
            PictureBox7.Visible = True
            PictureBox8.Visible = True
            score2.Text = CStr(score) + "/5"

        ElseIf questionCount = 6 And incorrectList.Count() > 0 Then
            GroupBox1.Visible = False
            resultsBox.Visible = True
            PictureBox1.Visible = False
            score2.Text = CStr(score) + "/5"
            question2.Text = incorrectList(0)
            feedbackOptions()
            questionMax = questionMax + 1
        End If


    End Sub




    Private Sub nextButton_Click(sender As Object, e As EventArgs) Handles nextButton.Click
        'updates the page based on the questions they got wrong, which detarmines the feedback they will recieve
        If questionMax < incorrectList.Count() Then
            question2.Text = incorrectList(questionMax)
            feedbackOptions()

            questionMax = questionMax + 1
        Else
            MessageBox.Show("You have reached the end")
            nextButton.Enabled = False
        End If

    End Sub

    Private Sub feedbackOptions()
        'makes sure the feedback corresponds to each particular question approapriately
        If question2.Text = "What date was the Boston Tea Party?" Then
            feedback.Text = "Correct Answer: December 16, 1773. Consider reading more about the Sons of Liberty to learn more about this topic "
        ElseIf question2.Text = "Which presidents died on July 4th?" Then
            feedback.Text = "Correct Answer: James Monroe, Thomas Jefferson, and John Adams. Consider reading more about the history of US presidens to learn more about this topic"
        ElseIf question2.Text = "Who was the 22nd president?" Then
            feedback.Text = "Correct Answer: Grover Cleveland. Consider reading more about the history of US presidens to learn more about this topic "
        ElseIf question2.Text = "On What date did the Civil War begin?" Then
            feedback.Text = "Correct Answer: April 12, 1861. Consider reading more about the Civil War to learn more about this topic"
        ElseIf question2.Text = "Who were the authors of the Federalist Papers?" Then
            feedback.Text = "Correct Answer: Jon Jay, James Madison, Alexander Hamilton. Consider reading more about the Revolutionary War to learn more about this topic"
        ElseIf question2.Text = "How many presidents have been assassinated?" Then
            feedback.Text = "Correct Answer: 4. Consider reading more about the history of US presidents to learn more about this topic"
        ElseIf question2.Text = "On what date did the war of 1812 end?" Then
            feedback.Text = "Correct Answer: February 15, 1815. Consider reading more about the war of 1812 to learn more about this topic"
        ElseIf question2.Text = "Where was George Washington born?" Then
            feedback.Text = "Correct Answer: Virginia. Consider reading more about the history of US presidents to learn more about this topic"
        ElseIf question2.Text = "How did Alexander Hamilton die?" Then
            feedback.Text = "Correct Answer: gunshot wound. Consider reading more about Alexander Hamilton to learn more about this topic"
        ElseIf question2.Text = "What was the 13th state to enter the US?" Then
            feedback.Text = "Correct Answer: Rhode Island. Consider reading more about the history of US states to learn more about this topic"
        ElseIf question2.Text = "What moto convinced Americans that it was their God given destiny to rule North America?" Then
            feedback.Text = "Correct Answer: Manifest Destiny. Consider reading more about the history of American ideals to learn more about this topic"
        ElseIf question2.Text = "Who was the first black senator?" Then
            feedback.Text = "Correct Answer: Hiram Revels. Consider reading more about Reconstruction to learn more about this topic"
        ElseIf question2.Text = "What date did the American Revolution end?" Then
            feedback.Text = "Correct Answer: September 3, 1783. Consider reading more about the Revolutionary War to learn more about this topic"
        ElseIf question2.Text = "How many amendments are there to the Constituion?" Then
            feedback.Text = "Correct Answer: 27. Consider reading more about the US Constitution to learn more about this topic"
        ElseIf question2.Text = "When did the US stop having a national bank?" Then
            feedback.Text = "Correct Answer: 1836. Consider reading more about the presidency of Andrew Jackson to learn more about this topic"
        End If

    End Sub


End Class