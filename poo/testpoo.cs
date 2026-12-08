class School
{
    private int nbStudents;
    private string name;

    public School()
    {
        name = "default";
    }

    public School(string name)
    {
        this.name = name;
    }

    public int GetNbStudents() => nbStudents;

    public void subscribeNewStudent()
    {
        //appliquer des controles de verification
        nbStudents++;
    }

}
//@dataclass
record Student(string name);

class StudentClass
{
    private string name;

    public StudentClass(string name)
    {
        this.name = name;
    }

    public string GetName() => name;
}

class Test
{
    public static void Main(String[] args)
    {
        var uimm = new School();
        //uimm.nbStudents = 12;
        var gaelStudent = new Student("gael");
        var gaelBisStudent = new Student("gael");
        Console.WriteLine(gaelStudent == gaelBisStudent);

        var gaelStudentClass = new StudentClass("gael");
        var gaelBisStudentClass = new StudentClass("gael");
        Console.WriteLine(gaelStudentClass == gaelBisStudentClass);
    }
}