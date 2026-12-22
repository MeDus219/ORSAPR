namespace Wrapper
{
    using Kompas6API5;
    using Kompas6Constants3D;
    using Model;

    /// <summary>
    /// Выполняет пошаговое построение 3D-модели компьютерной аудиоколонки
    /// в системе автоматизированного проектирования КОМПАС-3D.
    /// </summary>
    public class AudioSpeakerBuilder
    {
        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AudioSpeakerBuilder"/>
        /// и создаёт обёртку для взаимодействия с КОМПАС-3D.
        /// </summary>
        public AudioSpeakerBuilder()
        {
            _wrapper = new KompasWrapper();
        }

        /// <summary>
        /// Проверяет геометрические ограничения параметров, запускает КОМПАС-3D
        /// и последовательно строит корпус, внутреннюю полость и отверстия динамиков.
        /// </summary>
        /// <param name="parameters">Объект параметров компьютерной аудиоколонки.</param>
        public void Build(SpeakerParameters parameters)
        {
            parameters.CheckDependentParametersValue();

            _wrapper.OpenCAD();
            _wrapper.CreateDocument3D();

            BuildMainBox(parameters.Width, parameters.Height, parameters.Depth);
            ApplyShellOperation(
                parameters.Width,
                parameters.Height,
                parameters.Depth,
                parameters.WallThickness);
            CutSpeakerHoles(parameters);
        }

        /// <summary>
        /// Строит основной сплошной параллелепипед корпуса колонки
        /// путём выдавливания прямоугольного эскиза на базовой плоскости XOY.
        /// </summary>
        /// <param name="w">Ширина корпуса W, мм.</param>
        /// <param name="h">Высота корпуса H, мм.</param>
        /// <param name="d">Глубина корпуса D, мм.</param>
        private void BuildMainBox(double w, double h, double d)
        {
            ksEntity sketchEntity = _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOY);
            ksSketchDefinition sketchDef = (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateRectangle(doc2D, 0.0, 0.0, w, h);
            sketchDef.EndEdit();

            _wrapper.ExtrudeFace(sketchEntity, d);
        }

        /// <summary>
        /// Формирует замкнутую внутреннюю полость корпуса с заданной толщиной стенок T
        /// путём вырезания внутреннего параллелепипеда на смещённой плоскости.
        /// </summary>
        /// <param name="w">Ширина корпуса W, мм.</param>
        /// <param name="h">Высота корпуса H, мм.</param>
        /// <param name="d">Глубина корпуса D, мм.</param>
        /// <param name="t">Толщина стенок корпуса T, мм.</param>
        private void ApplyShellOperation(double w, double h, double d, double t)
        {
            ksEntity sketchEntity = _wrapper.CreateOffsetSketch(
                (short)Obj3dType.o3d_planeXOY,
                t);
            ksSketchDefinition sketchDef = (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateRectangle(doc2D, t, t, w - t, h - t);
            sketchDef.EndEdit();

            _wrapper.CutExtrudeNormal(sketchEntity, d - (2.0 * t));
        }

        /// <summary>
        /// Вырезает сквозные круглые отверстия под нижний и верхний динамики
        /// на лицевой панели корпуса согласно рассчитанным координатам.
        /// </summary>
        /// <param name="parameters">Объект параметров с размерами и отступами динамиков.</param>
        private void CutSpeakerHoles(SpeakerParameters parameters)
        {
            double centerX = parameters.Width / 2.0;
            double lowerRadius = parameters.LowerDiameter / 2.0;
            double upperRadius = parameters.UpperDiameter / 2.0;

            double lowerCenterY = SpeakerParameters.OffsetN1 + lowerRadius;
            double upperCenterY =
                SpeakerParameters.OffsetN1
                + parameters.LowerDiameter
                + SpeakerParameters.Gap
                + upperRadius;

            ksEntity sketchEntity = _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOY);
            ksSketchDefinition sketchDef = (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateCircle(doc2D, centerX, lowerCenterY, lowerRadius);
            _wrapper.CreateCircle(doc2D, centerX, upperCenterY, upperRadius);
            sketchDef.EndEdit();

            _wrapper.CutExtrudeFace(sketchEntity, parameters.WallThickness + 1.0);
        }
    }
}