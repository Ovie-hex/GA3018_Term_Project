using GA3018_Term_Project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace GA3018_Term_Project.Repository
{
    internal static class InitalSources
    {
        public static Source[] All() => [
            // FrontEnd (UI 및 시각적 표현)
            new(0, "인 게임 캐릭터 화면", SourceType.FrontEnd, "왼쪽 아래에 아바타 표시하고 체력 및 버프 표시", "https://i.postimg.cc/sfJ14Msd/image.png"),
            new(0, "행동 선택 메뉴 UI", SourceType.FrontEnd, "캐릭터 선택 시 이동(Move), 공격(Attack), 대기(Skip) 커맨드 창 출력", "https://i.postimg.cc/tTWkMhDm/image.png"),
            new(0, "상단 안내 메시지 배너", SourceType.FrontEnd, "현재 진행 상태 및 유저에게 필요한 행동 지침(예: Select a destination) 표시", "https://i.postimg.cc/fRVxPcRm/image.png"),
            new(0, "이동 가능 타일 하이라이트", SourceType.FrontEnd, "선택된 캐릭터의 이동력에 따라 도달 가능한 타일을 초록색 반투명 영역으로 시각화", "https://i.postimg.cc/j287g2Vg/image.png"),
            new(0, "타일맵 지형 렌더링", SourceType.FrontEnd, "평지, 숲, 산, 물, 마을 등 다양한 지형 타일셋을 그리드 기반으로 화면에 출력", "https://i.postimg.cc/xCnN9Mnq/image.png"),

            // BackEnd (핵심 로직 및 연산)
            new(0, "길찾기 알고리즘(A*)", SourceType.BackEnd, "지형별 이동 비용과 장애물을 계산하여 목적지까지의 최단 이동 경로 산출", "https://i.postimg.cc/QMrHq19X/image.png"),
            new(0, "전투 데미지 계산 엔진", SourceType.BackEnd, "공격력, 방어력, 상성, 지형 보너스 등을 종합하여 최종 데미지 및 명중률 연산", "https://i.postimg.cc/fLPs8Q2J/image.png"),

            // DataManage (데이터 저장, 로드 및 테이블)
            new(0, "캐릭터 스탯 및 성장 데이터", SourceType.DataManage, "직업(Warrior 등), 레벨, 최대 HP, 공격력, 이동력 등 기본 능력치 테이블 관리", "https://i.postimg.cc/2SxV234B/image.png"),
            new(0, "지형 속성 테이블 관리", SourceType.DataManage, "숲, 산, 평지 등 각 타일별 이동 소모 코스트 및 방어/회피 보정치 데이터 정의", "https://i.postimg.cc/1RNXbvp2/image.png"),

            // GameManage (게임 흐름 및 상태 제어)
            new(0, "턴제 페이즈 매니저", SourceType.GameManage, "플레이어 턴과 적 AI 턴의 전환을 제어하고 턴 시작/종료 시점의 이벤트 처리", "https://i.postimg.cc/bYbYmsPp/image.png"),
            new(0, "유닛 행동 완료 상태 관리", SourceType.GameManage, "해당 턴에 행동을 마친 캐릭터를 비활성화(어둡게 표시) 처리하고 중복 행동 방지", "https://i.postimg.cc/d0pvBKSG/image.png"),
        ];

    }

    public class EfSourceRepository : RepositoryInterface
    {
        public EfSourceRepository()
        {
            using EfSourceDb db = new();
            if (db.Database.EnsureCreated())
            {
                db.Sources.AddRange(InitalSources.All());
                db.SaveChanges();
            }
        }

        public List<Source> GetAllSource()
        {
            using EfSourceDb db = new();
            return db.Sources.OrderBy(s => s.Id).ToList();
        }

        public List<Source> GetSource(string text)
        {
            using EfSourceDb db = new();
            return db.Sources
             .Where(s => s.Name != null && s.Name.Contains(text.Trim()))
             .ToList();
        }

        public void AddSource(Source s)
        {
            using EfSourceDb db = new();
            db.Sources.Add(s);
            db.SaveChanges();
        }

        public void RemoveSource(int id)
        {
            using EfSourceDb db = new();
            Source? found = db.Sources.Find(id);
            if (found is null) return;
            db.Sources.Remove(found);
            db.SaveChanges();
        }
    }
}
