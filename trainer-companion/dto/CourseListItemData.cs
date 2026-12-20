namespace trainer_companion.dto
{
    internal class CourseListItemData
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string InstitutionName { get; set; } = "";
        public string InstitutionEmail { get; set; } = "";
        public int TraineeCount { get; set; }
    }
}
