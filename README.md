# 1주차 과제 : 나만의 디지털 명함 제작기
-이름 : 지현우 (22017095)

- 핵심기능: 배경 랜덤 변경, 인스타그램 연결, 이미지 변경, 이미지 테두리 효과

  ##실행 화면
  <img width="800" height="472" alt="image" src="https://github.com/user-attachments/assets/70498d89-d013-4b8a-a168-b3c2cb8e7111" />

##구현시 어려웠던 점
- "사진 변경" 버튼을 눌렀을 때
- 'pictureBox1.Image = Properties.Resources.image2;'만 넣으면 이미지가 한번 밖에 변경이 안되지만,
- if,else문을 넣어
- if (isImage1)
{
    pictureBox1.Image = Properties.Resources.image2;
}
else
{
    pictureBox1.Image = Properties.Resources.image1;
}
여러번 눌렀을 때에도 작동이 되게 만들었습니다. 
